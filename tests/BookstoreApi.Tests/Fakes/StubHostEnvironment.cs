using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace BookstoreApi.Tests.Fakes;

/// <summary>Minimal host environment so the repository can resolve its file path in tests.</summary>
internal sealed class StubHostEnvironment : IHostEnvironment
{
    public string EnvironmentName { get; set; } = "Test";
    public string ApplicationName { get; set; } = "BookstoreApi.Tests";
    public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
}
