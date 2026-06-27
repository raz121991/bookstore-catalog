using BookstoreApi.Models;

namespace BookstoreApi.Services;

/// <summary>
/// Application logic over the catalog. Write operations return an outcome the
/// controller maps to a status code, so the business rules (a duplicate ISBN is a
/// conflict, a missing ISBN is a not-found) live here rather than in the
/// controller or the repository.
/// </summary>
public interface IBookService
{
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default);

    Task<AddBookResult> AddAsync(Book book, CancellationToken cancellationToken = default);

    Task<UpdateBookResult> UpdateAsync(Book book, CancellationToken cancellationToken = default);

    Task<DeleteBookResult> DeleteAsync(string isbn, CancellationToken cancellationToken = default);
}

public enum AddBookResult
{
    Added,
    DuplicateIsbn,
}

public enum UpdateBookResult
{
    Updated,
    NotFound,
}

public enum DeleteBookResult
{
    Deleted,
    NotFound,
}
