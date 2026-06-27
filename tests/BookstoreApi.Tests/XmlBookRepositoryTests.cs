using BookstoreApi.Configuration;
using BookstoreApi.Models;
using BookstoreApi.Persistence;
using BookstoreApi.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace BookstoreApi.Tests;

public sealed class XmlBookRepositoryTests : IDisposable
{
    private const string SampleXml = """
        <?xml version="1.0" encoding="UTF-8"?>
        <bookstore>
          <book category="web" cover="paperback">
            <isbn>9031234567897</isbn>
            <title lang="en">XQuery Kick Start</title>
            <author>James McGovern</author>
            <author>Per Bothner</author>
            <author>Kurt Cagle</author>
            <year>2003</year>
            <price>49.99</price>
          </book>
        </bookstore>
        """;

    private readonly string _directory;

    public XmlBookRepositoryTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "bookstore-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
    }

    public void Dispose()
    {
        // Best-effort cleanup of the temp directory; a leftover temp file is harmless.
        try
        {
            Directory.Delete(_directory, recursive: true);
        }
        catch (IOException)
        {
        }
    }

    [Fact]
    public async Task SavedBook_RoundTripsThroughFile_WithAllFieldsAndAttributes()
    {
        var path = PathFor("roundtrip.xml");
        var original = new Book
        {
            Isbn = "9031234567897",
            Title = "XQuery Kick Start",
            Language = "en",
            Authors = ["James McGovern", "Per Bothner", "Kurt Cagle"],
            Category = "web",
            Cover = "paperback",
            Year = 2003,
            Price = 49.99m,
        };

        Assert.True(await CreateRepository(path).AddAsync(original));

        // A fresh instance proves the data was persisted to disk, not just held in memory.
        var loaded = await CreateRepository(path).GetByIsbnAsync(original.Isbn);

        Assert.NotNull(loaded);
        Assert.Equal(original.Title, loaded!.Title);
        Assert.Equal(original.Language, loaded.Language);
        Assert.Equal(original.Authors, loaded.Authors);
        Assert.Equal(original.Category, loaded.Category);
        Assert.Equal(original.Cover, loaded.Cover);
        Assert.Equal(original.Year, loaded.Year);
        Assert.Equal(original.Price, loaded.Price);
    }

    [Fact]
    public async Task GetAll_MissingFile_ReturnsEmpty()
    {
        var books = await CreateRepository(PathFor("does-not-exist.xml")).GetAllAsync();

        Assert.Empty(books);
    }

    [Fact]
    public async Task GetAll_EmptyFile_ReturnsEmpty()
    {
        var path = PathFor("empty.xml");
        await File.WriteAllTextAsync(path, string.Empty);

        var books = await CreateRepository(path).GetAllAsync();

        Assert.Empty(books);
    }

    [Fact]
    public async Task GetAll_ParsesMultipleAuthorsAndAttributes()
    {
        var path = PathFor("sample.xml");
        await File.WriteAllTextAsync(path, SampleXml);

        var book = Assert.Single(await CreateRepository(path).GetAllAsync());

        Assert.Equal(new[] { "James McGovern", "Per Bothner", "Kurt Cagle" }, book.Authors);
        Assert.Equal("web", book.Category);
        Assert.Equal("paperback", book.Cover);
        Assert.Equal("en", book.Language);
        Assert.Equal(49.99m, book.Price);
    }

    [Fact]
    public async Task AddAsync_DuplicateIsbn_ReturnsFalseAndKeepsOne()
    {
        var path = PathFor("dupe.xml");
        var repository = CreateRepository(path);
        await repository.AddAsync(TestData.Book(isbn: "9051234567897", title: "First"));

        var added = await repository.AddAsync(TestData.Book(isbn: "9051234567897", title: "Second"));

        Assert.False(added);
        Assert.Single(await repository.GetAllAsync());
    }

    [Fact]
    public async Task UpdateAsync_MissingIsbn_ReturnsFalse()
    {
        var added = await CreateRepository(PathFor("update-missing.xml"))
            .UpdateAsync(TestData.Book(isbn: "0000000000000"));

        Assert.False(added);
    }

    [Fact]
    public async Task DeleteAsync_ExistingIsbn_RemovesAndPersists()
    {
        var path = PathFor("delete.xml");
        var repository = CreateRepository(path);
        await repository.AddAsync(TestData.Book(isbn: "9051234567897"));

        Assert.True(await repository.DeleteAsync("9051234567897"));
        Assert.Empty(await CreateRepository(path).GetAllAsync());
    }

    private string PathFor(string fileName) => Path.Combine(_directory, fileName);

    private XmlBookRepository CreateRepository(string filePath)
    {
        var options = Options.Create(new BookStoreOptions { FilePath = filePath });
        var environment = new StubHostEnvironment { ContentRootPath = _directory };
        return new XmlBookRepository(options, environment, NullLogger<XmlBookRepository>.Instance);
    }
}
