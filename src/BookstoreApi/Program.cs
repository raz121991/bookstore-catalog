using BookstoreApi.Configuration;
using BookstoreApi.Persistence;
using BookstoreApi.Reporting;
using BookstoreApi.Services;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;

const string AngularDevCors = "AngularDevClient";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Let the Angular dev server (a different origin in development) call the API.
// Production CORS depends on where the client is hosted and is left to deployment.
builder.Services.AddCors(options => options.AddPolicy(AngularDevCors, policy =>
    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

// Return validation and error responses as RFC 7807 ProblemDetails.
builder.Services.AddProblemDetails();

// Fail fast at startup if the catalog path is missing for the active environment,
// rather than surfacing a confusing error on the first request.
builder.Services
    .AddOptions<BookStoreOptions>()
    .Bind(builder.Configuration.GetSection(BookStoreOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Singleton so the repository's write lock is shared across all requests.
builder.Services.AddSingleton<IBookRepository, XmlBookRepository>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddSingleton<HtmlReportWriter>();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Bookstore Catalog API",
        Version = "v1",
        Description = "CRUD and HTML reporting over an XML-backed bookstore catalog."
    });
});

var app = builder.Build();

CatalogInitializer.EnsureCatalogExists(
    app.Environment,
    app.Services.GetRequiredService<IOptions<BookStoreOptions>>().Value,
    app.Logger);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors(AngularDevCors);
}
else
{
    // Turn unhandled exceptions into ProblemDetails instead of leaking details.
    app.UseExceptionHandler();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
