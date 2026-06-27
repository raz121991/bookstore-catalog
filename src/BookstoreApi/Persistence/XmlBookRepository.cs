using System.Text;
using System.Xml;
using System.Xml.Linq;
using BookstoreApi.Configuration;
using BookstoreApi.Models;
using Microsoft.Extensions.Options;

namespace BookstoreApi.Persistence;

/// <summary>
/// Stores the catalog in a single XML file. All access goes through one
/// semaphore: the file is a shared resource, so overlapping writers would lose
/// updates and a reader could otherwise observe a half-written file. Serializing
/// reads as well is cheap for a single small file and keeps the locking obvious.
/// </summary>
/// <remarks>
/// This guard is in-process only, which is the accepted limitation of single-file
/// storage. Writes go to a temporary file that is then swapped in, so an
/// interrupted write cannot truncate the live catalog.
/// </remarks>
public sealed class XmlBookRepository : IBookRepository
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _filePath;
    private readonly ILogger<XmlBookRepository> _logger;

    public XmlBookRepository(
        IOptions<BookStoreOptions> options,
        IHostEnvironment environment,
        ILogger<XmlBookRepository> logger)
    {
        _filePath = CatalogLocation.Resolve(options.Value.FilePath, environment.ContentRootPath);
        _logger = logger;
    }

    public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return await LoadAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var books = await LoadAsync(cancellationToken);
            return books.FirstOrDefault(book => book.Isbn == isbn);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var books = await LoadAsync(cancellationToken);
            if (books.Any(existing => existing.Isbn == book.Isbn))
            {
                return false;
            }

            books.Add(book);
            await SaveAsync(books, cancellationToken);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var books = await LoadAsync(cancellationToken);
            var index = books.FindIndex(existing => existing.Isbn == book.Isbn);
            if (index < 0)
            {
                return false;
            }

            books[index] = book;
            await SaveAsync(books, cancellationToken);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> DeleteAsync(string isbn, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var books = await LoadAsync(cancellationToken);
            if (books.RemoveAll(book => book.Isbn == isbn) == 0)
            {
                return false;
            }

            await SaveAsync(books, cancellationToken);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<Book>> LoadAsync(CancellationToken cancellationToken)
    {
        var file = new FileInfo(_filePath);
        if (!file.Exists || file.Length == 0)
        {
            _logger.LogDebug("Catalog file {Path} is missing or empty; treating it as no books.", _filePath);
            return [];
        }

        await using var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var document = await XDocument.LoadAsync(stream, LoadOptions.None, cancellationToken);
        return document.Root is null
            ? []
            : document.Root.Elements("book").Select(ReadBook).ToList();
    }

    private async Task SaveAsync(IReadOnlyCollection<Book> books, CancellationToken cancellationToken)
    {
        var document = new XDocument(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement("bookstore", books.Select(WriteBook)));

        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        var settings = new XmlWriterSettings
        {
            Async = true,
            Indent = true,
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
        };

        var tempPath = _filePath + ".tmp";
        await using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
        await using (var writer = XmlWriter.Create(stream, settings))
        {
            await document.SaveAsync(writer, cancellationToken);
        }

        File.Move(tempPath, _filePath, overwrite: true);
    }

    private static Book ReadBook(XElement element)
    {
        var title = element.Element("title");

        // The explicit casts on XElement/XAttribute parse with XML (invariant)
        // rules, so prices and years are read the same way on any machine locale.
        return new Book
        {
            Isbn = (string?)element.Element("isbn") ?? string.Empty,
            Title = title?.Value ?? string.Empty,
            Language = (string?)title?.Attribute("lang"),
            Authors = element.Elements("author").Select(author => author.Value).ToList(),
            Category = (string?)element.Attribute("category"),
            Cover = (string?)element.Attribute("cover"),
            Year = (int?)element.Element("year") ?? 0,
            Price = (decimal?)element.Element("price") ?? 0m,
        };
    }

    private static XElement WriteBook(Book book)
    {
        var element = new XElement("book");
        if (!string.IsNullOrWhiteSpace(book.Category))
        {
            element.SetAttributeValue("category", book.Category);
        }

        if (!string.IsNullOrWhiteSpace(book.Cover))
        {
            element.SetAttributeValue("cover", book.Cover);
        }

        element.Add(new XElement("isbn", book.Isbn));

        var title = new XElement("title", book.Title);
        if (!string.IsNullOrWhiteSpace(book.Language))
        {
            title.SetAttributeValue("lang", book.Language);
        }

        element.Add(title);
        element.Add(book.Authors.Select(author => new XElement("author", author)));
        element.Add(new XElement("year", book.Year));
        element.Add(new XElement("price", book.Price));
        return element;
    }
}
