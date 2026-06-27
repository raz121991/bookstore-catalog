using BookstoreApi.Models;

namespace BookstoreApi.Contracts;

/// <summary>
/// Manual mapping between the API contract and the domain model. The model is
/// small enough that hand-written mapping is clearer than a mapping library and
/// keeps the two shapes free to diverge.
/// </summary>
public static class BookMappings
{
    public static Book ToBook(this BookRequest request) => new()
    {
        Isbn = request.Isbn,
        Title = request.Title,
        Language = request.Language,
        Authors = request.Authors,
        Category = request.Category,
        Cover = request.Cover,
        Year = request.Year,
        Price = request.Price,
    };

    public static BookResponse ToResponse(this Book book) => new()
    {
        Isbn = book.Isbn,
        Title = book.Title,
        Language = book.Language,
        Authors = book.Authors,
        Category = book.Category,
        Cover = book.Cover,
        Year = book.Year,
        Price = book.Price,
    };
}
