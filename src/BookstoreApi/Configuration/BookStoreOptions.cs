using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.Configuration;

/// <summary>
/// Settings that tell the API where the XML catalog lives. The path differs
/// between environments (tests and production must not share a file), so it is
/// bound from configuration instead of being hard-coded.
/// </summary>
public sealed class BookStoreOptions
{
    public const string SectionName = "BookStore";

    /// <summary>
    /// Path to the catalog XML file. Relative paths are resolved against the
    /// application content root; absolute paths are used as-is.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string FilePath { get; set; } = string.Empty;
}
