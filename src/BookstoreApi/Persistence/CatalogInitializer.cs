using BookstoreApi.Configuration;

namespace BookstoreApi.Persistence;

/// <summary>
/// Copies the bundled sample catalog to the configured path on first run, so a
/// fresh checkout has data to read. The committed seed file is never written to;
/// all changes go to the copy.
/// </summary>
public static class CatalogInitializer
{
    private const string SeedRelativePath = "Data/books.seed.xml";

    public static void EnsureCatalogExists(IHostEnvironment environment, BookStoreOptions options, ILogger logger)
    {
        var target = CatalogLocation.Resolve(options.FilePath, environment.ContentRootPath);
        if (File.Exists(target))
        {
            return;
        }

        var seed = Path.Combine(environment.ContentRootPath, SeedRelativePath);
        if (!File.Exists(seed))
        {
            logger.LogWarning(
                "No catalog at {CatalogPath} and no seed at {SeedPath}; starting with an empty catalog.",
                target, seed);
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(seed, target);
        logger.LogInformation("Created catalog at {CatalogPath} from the bundled sample.", target);
    }
}
