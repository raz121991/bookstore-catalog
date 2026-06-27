namespace BookstoreApi.Models;

/// <summary>
/// A book in the catalog. ISBN is the identity used for every lookup and change.
/// The XML attributes (book category and cover, title language) are kept on the
/// model so they survive a load/save round-trip.
/// </summary>
public sealed class Book
{
    public required string Isbn { get; init; }

    public required string Title { get; init; }

    /// <summary>Value of the <c>lang</c> attribute on the title element, when present.</summary>
    public string? Language { get; init; }

    public IReadOnlyList<string> Authors { get; init; } = [];

    public string? Category { get; init; }

    /// <summary>Optional <c>cover</c> attribute on the book element.</summary>
    public string? Cover { get; init; }

    public int Year { get; init; }

    public decimal Price { get; init; }
}
