using BookstoreApi.Models;
using BookstoreApi.Persistence;

namespace BookstoreApi.Tests.Fakes;

/// <summary>
/// In-memory repository that mirrors the XML repository's outcome contract, so the
/// service can be tested without touching the file system.
/// </summary>
internal sealed class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _books;

    public InMemoryBookRepository(params Book[] seed) => _books = [.. seed];

    public Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Book>>([.. _books]);

    public Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default) =>
        Task.FromResult(_books.FirstOrDefault(book => book.Isbn == isbn));

    public Task<bool> AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        if (_books.Any(existing => existing.Isbn == book.Isbn))
        {
            return Task.FromResult(false);
        }

        _books.Add(book);
        return Task.FromResult(true);
    }

    public Task<bool> UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        var index = _books.FindIndex(existing => existing.Isbn == book.Isbn);
        if (index < 0)
        {
            return Task.FromResult(false);
        }

        _books[index] = book;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(string isbn, CancellationToken cancellationToken = default) =>
        Task.FromResult(_books.RemoveAll(book => book.Isbn == isbn) > 0);
}
