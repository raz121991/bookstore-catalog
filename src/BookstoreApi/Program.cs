using BookstoreApi.Configuration;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Return validation and error responses as RFC 7807 ProblemDetails.
builder.Services.AddProblemDetails();

// Fail fast at startup if the catalog path is missing for the active environment,
// rather than surfacing a confusing error on the first request.
builder.Services
    .AddOptions<BookStoreOptions>()
    .Bind(builder.Configuration.GetSection(BookStoreOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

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

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
