using BookstoreApi.Services;
using BookstoreApi.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookstoreApi.Tests;

public class BookServiceTests
{
    private static BookService CreateService(InMemoryBookRepository repository) =>
        new(repository, NullLogger<BookService>.Instance);

    [Fact]
    public async Task AddAsync_NewIsbn_ReturnsAdded()
    {
        var service = CreateService(new InMemoryBookRepository());

        var result = await service.AddAsync(TestData.Book(isbn: "9051234567897"));

        Assert.Equal(AddBookResult.Added, result);
    }

    [Fact]
    public async Task AddAsync_DuplicateIsbn_IsRejected()
    {
        var existing = TestData.Book(isbn: "9051234567897");
        var service = CreateService(new InMemoryBookRepository(existing));

        var result = await service.AddAsync(TestData.Book(isbn: "9051234567897", title: "Different"));

        Assert.Equal(AddBookResult.DuplicateIsbn, result);
    }

    [Fact]
    public async Task UpdateAsync_MissingIsbn_ReturnsNotFound()
    {
        var service = CreateService(new InMemoryBookRepository());

        var result = await service.UpdateAsync(TestData.Book(isbn: "0000000000000"));

        Assert.Equal(UpdateBookResult.NotFound, result);
    }

    [Fact]
    public async Task UpdateAsync_ExistingIsbn_ReturnsUpdated()
    {
        var existing = TestData.Book(isbn: "9051234567897");
        var service = CreateService(new InMemoryBookRepository(existing));

        var result = await service.UpdateAsync(TestData.Book(isbn: "9051234567897", price: 12.50m));

        Assert.Equal(UpdateBookResult.Updated, result);
    }

    [Fact]
    public async Task DeleteAsync_MissingIsbn_ReturnsNotFound()
    {
        var service = CreateService(new InMemoryBookRepository());

        var result = await service.DeleteAsync("0000000000000");

        Assert.Equal(DeleteBookResult.NotFound, result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingIsbn_ReturnsDeleted()
    {
        var existing = TestData.Book(isbn: "9051234567897");
        var service = CreateService(new InMemoryBookRepository(existing));

        var result = await service.DeleteAsync("9051234567897");

        Assert.Equal(DeleteBookResult.Deleted, result);
    }
}
