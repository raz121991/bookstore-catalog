namespace BookstoreApi.Contracts;

/// <summary>
/// Book as returned by the JSON endpoints. Authors are kept as a list here; the
/// comma-separated form is only used by the HTML report.
/// </summary>
public sealed record BookResponse
{
    public required string Isbn { get; init; }

    public required string Title { get; init; }

    public string? Language { get; init; }

    public IReadOnlyList<string> Authors { get; init; } = [];

    public string? Category { get; init; }

    public string? Cover { get; init; }

    public int Year { get; init; }

    public decimal Price { get; init; }
}
