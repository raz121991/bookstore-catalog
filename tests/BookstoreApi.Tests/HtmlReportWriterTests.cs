using BookstoreApi.Reporting;

namespace BookstoreApi.Tests;

public class HtmlReportWriterTests
{
    private readonly HtmlReportWriter _writer = new();

    [Fact]
    public void Render_JoinsMultipleAuthorsWithCommas()
    {
        var book = TestData.Book(authors: ["James McGovern", "Per Bothner", "Kurt Cagle"]);

        var html = _writer.Render([book]);

        Assert.Contains("James McGovern, Per Bothner, Kurt Cagle", html);
    }

    [Fact]
    public void Render_IncludesEachReportColumnValue()
    {
        var book = TestData.Book(
            title: "Learning XML",
            authors: ["Erik T. Ray"],
            category: "web",
            year: 2003,
            price: 39.95m);

        var html = _writer.Render([book]);

        Assert.Contains("Learning XML", html);
        Assert.Contains("Erik T. Ray", html);
        Assert.Contains("web", html);
        Assert.Contains("2003", html);
        Assert.Contains("39.95", html);
    }

    [Fact]
    public void Render_EncodesMarkupInValues()
    {
        var book = TestData.Book(title: "Tom & Jerry <b>");

        var html = _writer.Render([book]);

        Assert.Contains("Tom &amp; Jerry &lt;b&gt;", html);
        Assert.DoesNotContain("<b>", html);
    }

    [Fact]
    public void Render_EmptyCatalog_ShowsPlaceholderRow()
    {
        var html = _writer.Render([]);

        Assert.Contains("No books in the catalog.", html);
    }
}
