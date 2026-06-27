# Bookstore Catalog

A small system for managing a bookstore's catalog. Books are stored in an XML file
(a deliberate constraint, not a database) and exposed through a .NET 10 Web API for
CRUD operations and an HTML report. A small Angular client is included as a bonus.

The **Web API is the primary deliverable**; the Angular app is an added demonstration
of full-stack range and can be ignored when reviewing the core work.

## Requirements

- .NET 10 SDK (the API targets `net10.0`).
- Node.js 20+ and npm, only if you want to run the Angular client.

## Layout

```
src/BookstoreApi        the Web API (controllers, services, persistence, reporting)
tests/BookstoreApi.Tests unit tests (xUnit)
client                  the Angular client (bonus)
```

## Running the API

```
dotnet run --project src/BookstoreApi --launch-profile http
```

The API listens on `http://localhost:5033`. Swagger UI is at
`http://localhost:5033/swagger` in Development.

On first run the catalog is seeded from `src/BookstoreApi/Data/books.seed.xml` into the
configured working file (`src/BookstoreApi/App_Data/books.xml` by default). The seed file
is never modified; all changes go to the working copy, which is git-ignored.

### Running the tests

```
dotnet test
```

## Running the Angular client (bonus)

The API must be running first (the client calls it on port 5033, and a development-only
CORS policy allows the dev server origin).

```
cd client
npm install
npm start
```

The client is served at `http://localhost:4200`. It provides a books table, an add/edit
form, delete with confirmation, and a view that embeds the HTML report.

## API endpoints

| Method | Route                 | Description              | Success | Errors        |
| ------ | --------------------- | ------------------------ | ------- | ------------- |
| GET    | `/api/books`          | List all books           | 200     | -             |
| GET    | `/api/books/{isbn}`   | Get a book by ISBN       | 200     | 404           |
| POST   | `/api/books`          | Add a book               | 201     | 400, 409      |
| PUT    | `/api/books/{isbn}`   | Update a book by ISBN    | 200     | 400, 404      |
| DELETE | `/api/books/{isbn}`   | Delete a book by ISBN    | 204     | 404           |
| GET    | `/api/reports/books`  | HTML report (`text/html`)| 200     | -             |

Errors are returned as RFC 7807 ProblemDetails: 404 for a missing ISBN, 409 when adding a
duplicate ISBN, and 400 for validation failures (including a mismatch between the ISBN in
the URL and the body on update).

## Configuration

The XML file path is environment-specific and read from configuration, not hard-coded:

```json
"BookStore": {
  "FilePath": "App_Data/books.xml"
}
```

`appsettings.Production.json` overrides this with an absolute path to show the per-environment
mechanism. Relative paths resolve against the application content root; absolute paths are used
as-is. The option is bound with the `IOptions` pattern and validated at startup, so a missing
path fails fast rather than on the first request.

## Key design decisions and tradeoffs

- **XML file, no database.** This is the assignment's constraint. The persistence detail is
  hidden behind `IBookRepository`, so the rest of the code is unaware of it and a database
  implementation could be dropped in later without touching the service or controllers.

- **Deliberately simple architecture.** This is a small CRUD service, so it is a conventional
  Web API: thin controllers map HTTP to a service; the service holds the business rules; a
  repository owns persistence. There is no separate Core project, no Clean Architecture, no
  CQRS or MediatR - they would add ceremony without paying for it here. The one seam that earns
  its place is the repository interface, because it isolates the file format and keeps the
  service testable.

- **Concurrency: serialized access plus atomic writes.** A single shared file is easy to
  corrupt, so the repository serializes all access through a `SemaphoreSlim` and writes by
  saving to a temporary file that is then swapped in. An interrupted write therefore cannot
  truncate the live catalog. `ReaderWriterLockSlim` was avoided on purpose: it is thread-affine
  and does not compose with `async`/`await` file I/O, and for one small file the benefit of
  concurrent reads is negligible. This guard is **in-process only** - see Known limitations.

- **The repository reports outcomes; the service assigns meaning.** Add/update/delete return a
  plain result (added vs. duplicate, updated/deleted vs. not found) instead of throwing. The
  existence check is performed atomically with the write under the lock, which avoids a
  check-then-act race, and the service turns each outcome into the right HTTP status. Expected
  client errors are handled as results rather than exceptions.

- **ISBN validated as 13 digits, checksum not enforced.** The sample data provided with the
  assignment uses ISBNs that do not satisfy the ISBN-13 check digit. Enforcing the checksum
  would reject the very data we are asked to store, so validation checks the format (exactly 13
  digits) and stops there. This is called out in the code as well.

- **Manual mapping, separate DTOs.** Request and response contracts are mapped to the domain
  model by hand. For a model this small that is clearer than a mapping library and keeps the
  API contract free to diverge from storage.

- **Report safety.** The HTML report HTML-encodes every value, so a title or author containing
  markup cannot break the page or inject into it.

## Known limitations

- **In-process locking only.** The write guard protects against concurrent requests within one
  process. It does not coordinate across multiple instances of the API or against a file edited
  by another program. That is the inherent limitation of single-file storage and would be
  solved by moving to a real datastore.
- **Whole-file read and write.** Every operation loads and (for writes) rewrites the entire
  file. This is fine for a bookstore-sized catalog but would not scale to very large datasets.
- **No paging, filtering, sorting, or authentication.** Out of scope for the assignment.
- **Test coverage is focused, not exhaustive.** The tests cover the behavior that matters -
  duplicate and not-found handling, the XML round-trip with multiple authors and attributes,
  missing/empty files, and comma-separated authors in the report - rather than chasing 100%.
- **The Angular client has no automated tests.** It is a bonus; the API is the deliverable.

## What I would do with more time

- Add API-level integration tests with `WebApplicationFactory` to cover routing, content
  negotiation, and the ProblemDetails responses end to end.
- Add optimistic concurrency (an ETag / version) so a client can detect a stale update.
- Introduce paging, filtering, and sorting on the list endpoint.
- Add authentication and authorization.
- Add a CI pipeline that builds, tests, and lints both the API and the client.
- Round out the Angular client with component tests and small UX touches (inline field-level
  server validation, optimistic list updates).
