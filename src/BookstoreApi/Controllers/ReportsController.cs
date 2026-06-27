using System.Text;
using BookstoreApi.Reporting;
using BookstoreApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreApi.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly IBookService _books;
    private readonly HtmlReportWriter _report;

    public ReportsController(IBookService books, HtmlReportWriter report)
    {
        _books = books;
        _report = report;
    }

    [HttpGet("books")]
    [Produces("text/html")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Books(CancellationToken cancellationToken)
    {
        var books = await _books.GetAllAsync(cancellationToken);
        return Content(_report.Render(books), "text/html", Encoding.UTF8);
    }
}
