using BookstoreApi.Models;

namespace BookstoreApi.Tests;

internal static class TestData
{
    /// <summary>Builds a book with sensible defaults so each test only states what it cares about.</summary>
    public static Book Book(
        string isbn = "9051234567897",
        string title = "A Title",
        string? language = "en",
        IReadOnlyList<string>? authors = null,
        string? category = "general",
        string? cover = null,
        int year = 2000,
        decimal price = 9.99m) => new()
        {
            Isbn = isbn,
            Title = title,
            Language = language,
            Authors = authors ?? ["Author One"],
            Category = category,
            Cover = cover,
            Year = year,
            Price = price,
        };
}
