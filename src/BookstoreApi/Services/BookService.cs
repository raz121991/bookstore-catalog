using BookstoreApi.Models;
using BookstoreApi.Persistence;

namespace BookstoreApi.Services;

public sealed class BookService : IBookService
{
    private readonly IBookRepository _repository;
    private readonly ILogger<BookService> _logger;

    public BookService(IBookRepository repository, ILogger<BookService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _repository.GetAllAsync(cancellationToken);

    public Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default) =>
        _repository.GetByIsbnAsync(isbn, cancellationToken);

    public async Task<AddBookResult> AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        if (!await _repository.AddAsync(book, cancellationToken))
        {
            return AddBookResult.DuplicateIsbn;
        }

        _logger.LogInformation("Added book {Isbn}.", book.Isbn);
        return AddBookResult.Added;
    }

    public async Task<UpdateBookResult> UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        if (!await _repository.UpdateAsync(book, cancellationToken))
        {
            return UpdateBookResult.NotFound;
        }

        _logger.LogInformation("Updated book {Isbn}.", book.Isbn);
        return UpdateBookResult.Updated;
    }

    public async Task<DeleteBookResult> DeleteAsync(string isbn, CancellationToken cancellationToken = default)
    {
        if (!await _repository.DeleteAsync(isbn, cancellationToken))
        {
            return DeleteBookResult.NotFound;
        }

        _logger.LogInformation("Deleted book {Isbn}.", isbn);
        return DeleteBookResult.Deleted;
    }
}
