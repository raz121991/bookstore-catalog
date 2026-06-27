using System.Globalization;
using System.Net;
using System.Text;
using BookstoreApi.Models;

namespace BookstoreApi.Reporting;

/// <summary>
/// Renders the catalog as a self-contained HTML table with the columns the spec
/// asks for: title, author(s), category, year and price. Multiple authors are
/// joined with commas. Every value is HTML-encoded so titles or names containing
/// markup characters cannot break (or inject into) the page.
/// </summary>
public sealed class HtmlReportWriter
{
    public string Render(IReadOnlyList<Book> books)
    {
        var html = new StringBuilder();
        html.Append("""
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8">
              <title>Bookstore catalog</title>
              <style>
                body { font-family: system-ui, Arial, sans-serif; margin: 2rem; color: #1a1a1a; }
                h1 { font-size: 1.4rem; margin-bottom: 1rem; }
                table { border-collapse: collapse; width: 100%; }
                caption { text-align: left; color: #666; margin-bottom: 0.5rem; }
                th, td { border: 1px solid #ccc; padding: 0.5rem 0.75rem; text-align: left; }
                th { background: #f4f4f4; }
                td.price, th.price { text-align: right; white-space: nowrap; }
              </style>
            </head>
            <body>
              <h1>Bookstore catalog</h1>
              <table>

            """);

        var caption = books.Count == 1 ? "1 book" : $"{books.Count} books";
        html.Append("    <caption>").Append(caption).Append("</caption>\n");
        html.Append("""
                <thead>
                  <tr><th>Title</th><th>Author(s)</th><th>Category</th><th>Year</th><th class="price">Price</th></tr>
                </thead>
                <tbody>

            """);

        if (books.Count == 0)
        {
            html.Append("    <tr><td colspan=\"5\">No books in the catalog.</td></tr>\n");
        }
        else
        {
            foreach (var book in books)
            {
                html.Append("    <tr>")
                    .Append("<td>").Append(Encode(book.Title)).Append("</td>")
                    .Append("<td>").Append(Encode(string.Join(", ", book.Authors))).Append("</td>")
                    .Append("<td>").Append(Encode(book.Category)).Append("</td>")
                    .Append("<td>").Append(book.Year.ToString(CultureInfo.InvariantCulture)).Append("</td>")
                    .Append("<td class=\"price\">").Append(book.Price.ToString("0.00", CultureInfo.InvariantCulture)).Append("</td>")
                    .Append("</tr>\n");
            }
        }

        html.Append("""
                </tbody>
              </table>
            </body>
            </html>
            """);

        return html.ToString();
    }

    private static string Encode(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);
}
