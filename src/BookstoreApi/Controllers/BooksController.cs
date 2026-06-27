using BookstoreApi.Contracts;
using BookstoreApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreApi.Controllers;

[ApiController]
[Route("api/books")]
[Produces("application/json")]
public sealed class BooksController : ControllerBase
{
    private readonly IBookService _books;

    public BooksController(IBookService books) => _books = books;

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<BookResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BookResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var books = await _books.GetAllAsync(cancellationToken);
        return Ok(books.Select(book => book.ToResponse()).ToList());
    }

    [HttpGet("{isbn}")]
    [ProducesResponseType<BookResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookResponse>> GetByIsbn(string isbn, CancellationToken cancellationToken)
    {
        var book = await _books.GetByIsbnAsync(isbn, cancellationToken);
        return book is null ? NotFoundProblem(isbn) : Ok(book.ToResponse());
    }

    [HttpPost]
    [ProducesResponseType<BookResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookResponse>> Add(BookRequest request, CancellationToken cancellationToken)
    {
        var book = request.ToBook();
        if (await _books.AddAsync(book, cancellationToken) == AddBookResult.DuplicateIsbn)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Duplicate ISBN",
                detail: $"A book with ISBN '{book.Isbn}' already exists.");
        }

        return CreatedAtAction(nameof(GetByIsbn), new { isbn = book.Isbn }, book.ToResponse());
    }

    [HttpPut("{isbn}")]
    [ProducesResponseType<BookResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookResponse>> Update(string isbn, BookRequest request, CancellationToken cancellationToken)
    {
        // The ISBN is the identity and cannot change through an update, so the
        // body must agree with the URL rather than silently overriding it.
        if (!string.Equals(isbn, request.Isbn, StringComparison.Ordinal))
        {
            ModelState.AddModelError(nameof(request.Isbn), "The ISBN in the URL and body must match.");
            return ValidationProblem(ModelState);
        }

        var book = request.ToBook();
        return await _books.UpdateAsync(book, cancellationToken) == UpdateBookResult.NotFound
            ? NotFoundProblem(isbn)
            : Ok(book.ToResponse());
    }

    [HttpDelete("{isbn}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string isbn, CancellationToken cancellationToken)
    {
        return await _books.DeleteAsync(isbn, cancellationToken) == DeleteBookResult.NotFound
            ? NotFoundProblem(isbn)
            : NoContent();
    }

    private ObjectResult NotFoundProblem(string isbn) => Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Book not found",
        detail: $"No book with ISBN '{isbn}' exists.");
}
