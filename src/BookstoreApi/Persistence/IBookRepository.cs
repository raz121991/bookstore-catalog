using BookstoreApi.Models;

namespace BookstoreApi.Persistence;

/// <summary>
/// Persistence for the catalog. The interface lets the service layer stay
/// unit-testable and keeps the XML-file details in one place.
/// </summary>
/// <remarks>
/// The add/update/delete methods report the outcome of the change rather than
/// throwing for the "already there" / "not found" cases. That keeps those checks
/// atomic with the write (no check-then-act race on the shared file); the service
/// layer turns the outcome into the right HTTP response.
/// </remarks>
public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default);

    /// <returns><c>true</c> if added; <c>false</c> if a book with the same ISBN already exists.</returns>
    Task<bool> AddAsync(Book book, CancellationToken cancellationToken = default);

    /// <returns><c>true</c> if updated; <c>false</c> if no book with that ISBN exists.</returns>
    Task<bool> UpdateAsync(Book book, CancellationToken cancellationToken = default);

    /// <returns><c>true</c> if deleted; <c>false</c> if no book with that ISBN exists.</returns>
    Task<bool> DeleteAsync(string isbn, CancellationToken cancellationToken = default);
}
