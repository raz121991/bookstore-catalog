using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.Contracts;

/// <summary>
/// Incoming payload for creating or replacing a book. The ISBN is validated as a
/// 13-digit string but the check digit is intentionally not enforced: the sample
/// data supplied with the assignment uses ISBNs that do not satisfy the ISBN-13
/// checksum, so rejecting them would refuse the very data we are asked to store.
/// </summary>
public sealed record BookRequest
{
    [Required]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN must be exactly 13 digits.")]
    public string Isbn { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string Title { get; init; } = string.Empty;

    public string? Language { get; init; }

    [Required]
    [MinLength(1, ErrorMessage = "At least one author is required.")]
    public List<string> Authors { get; init; } = [];

    [Required(AllowEmptyStrings = false)]
    public string Category { get; init; } = string.Empty;

    public string? Cover { get; init; }

    [Range(1450, 2100, ErrorMessage = "Year must be between 1450 and 2100.")]
    public int Year { get; init; }

    [Range(0.0, 100_000.0, ErrorMessage = "Price must be between 0 and 100000.")]
    public decimal Price { get; init; }
}
