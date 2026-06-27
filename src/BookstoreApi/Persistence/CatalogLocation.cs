namespace BookstoreApi.Persistence;

internal static class CatalogLocation
{
    /// <summary>
    /// Turns the configured catalog path into an absolute one. A relative value is
    /// resolved against the content root so it does not depend on the process's
    /// current working directory; an absolute value is used unchanged.
    /// </summary>
    public static string Resolve(string configuredPath, string contentRootPath) =>
        Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(contentRootPath, configuredPath);
}
