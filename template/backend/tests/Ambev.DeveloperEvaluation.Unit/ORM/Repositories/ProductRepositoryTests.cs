using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.ORM.Repositories;

public class ProductRepositoryTests
{
    private static DefaultContext CreateContext() =>
        new(new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static Product BuildProduct(string category = "electronics", decimal price = 99.90m) => new()
    {
        Id = Guid.NewGuid(),
        Title = "Test Product",
        Price = price,
        Description = "A test product",
        Category = category,
        Image = "https://img.test/p.jpg",
        Rating = new ProductRating { Rate = 4.5m, Count = 10 }
    };

    [Fact(DisplayName = "Given valid product When creating Then persists and returns product")]
    public async Task CreateAsync_ValidProduct_ReturnsPersistedProduct()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);
        var product = BuildProduct();

        var result = await repo.CreateAsync(product);

        result.Id.Should().Be(product.Id);
        context.Products.Count().Should().Be(1);
    }

    [Fact(DisplayName = "Given created product When getting by ID Then returns product with rating")]
    public async Task GetByIdAsync_ExistingProduct_ReturnsWithRating()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);
        var product = BuildProduct();
        await repo.CreateAsync(product);

        var result = await repo.GetByIdAsync(product.Id);

        result.Should().NotBeNull();
        result!.Title.Should().Be(product.Title);
        result.Rating.Rate.Should().Be(4.5m);
        result.Rating.Count.Should().Be(10);
    }

    [Fact(DisplayName = "Given unknown ID When getting by ID Then returns null")]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);

        var result = await repo.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given existing product When updating Then persists all changed fields")]
    public async Task UpdateAsync_ExistingProduct_PersistsChanges()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);
        var product = BuildProduct();
        await repo.CreateAsync(product);

        product.Title = "Updated Title";
        product.Price = 199.90m;
        product.Category = "clothing";
        await repo.UpdateAsync(product);

        var updated = await repo.GetByIdAsync(product.Id);
        updated!.Title.Should().Be("Updated Title");
        updated.Price.Should().Be(199.90m);
        updated.Category.Should().Be("clothing");
    }

    [Fact(DisplayName = "Given existing product When deleting Then returns true and removes from db")]
    public async Task DeleteAsync_ExistingProduct_ReturnsTrueAndRemoves()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);
        var product = BuildProduct();
        await repo.CreateAsync(product);

        var result = await repo.DeleteAsync(product.Id);

        result.Should().BeTrue();
        context.Products.Count().Should().Be(0);
    }

    [Fact(DisplayName = "Given unknown ID When deleting Then returns false")]
    public async Task DeleteAsync_UnknownId_ReturnsFalse()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);

        var result = await repo.DeleteAsync(Guid.NewGuid());

        result.Should().BeFalse();
    }

    [Fact(DisplayName = "Given multiple products When getting all Then returns queryable with all")]
    public async Task GetAll_WithProducts_ReturnsAll()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);
        await repo.CreateAsync(BuildProduct("cat1"));
        await repo.CreateAsync(BuildProduct("cat2"));
        await repo.CreateAsync(BuildProduct("cat1"));

        var result = repo.GetAll().ToList();

        result.Should().HaveCount(3);
    }

    [Fact(DisplayName = "Given empty database When getting all Then returns empty queryable")]
    public async Task GetAll_NoProducts_ReturnsEmpty()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);

        var result = repo.GetAll().ToList();

        result.Should().BeEmpty();
    }

    [Fact(DisplayName = "Given products in different categories When filtering by category Then returns only matching")]
    public async Task GetByCategory_ExistingCategory_ReturnsOnlyMatchingProducts()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);
        await repo.CreateAsync(BuildProduct("electronics"));
        await repo.CreateAsync(BuildProduct("electronics"));
        await repo.CreateAsync(BuildProduct("clothing"));

        var result = repo.GetByCategory("electronics").ToList();

        result.Should().HaveCount(2);
        result.All(p => p.Category == "electronics").Should().BeTrue();
    }

    [Fact(DisplayName = "Given non-existent category When filtering Then returns empty")]
    public async Task GetByCategory_UnknownCategory_ReturnsEmpty()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);
        await repo.CreateAsync(BuildProduct("electronics"));

        var result = repo.GetByCategory("sports").ToList();

        result.Should().BeEmpty();
    }

    [Fact(DisplayName = "Given products with duplicate categories When getting categories Then returns distinct list")]
    public async Task GetCategoriesAsync_WithDuplicates_ReturnsDistinct()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);
        await repo.CreateAsync(BuildProduct("electronics"));
        await repo.CreateAsync(BuildProduct("electronics"));
        await repo.CreateAsync(BuildProduct("clothing"));
        await repo.CreateAsync(BuildProduct("books"));

        var result = (await repo.GetCategoriesAsync()).ToList();

        result.Should().HaveCount(3);
        result.Should().Contain(new[] { "electronics", "clothing", "books" });
    }

    [Fact(DisplayName = "Given no products When getting categories Then returns empty list")]
    public async Task GetCategoriesAsync_NoProducts_ReturnsEmpty()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);

        var result = await repo.GetCategoriesAsync();

        result.Should().BeEmpty();
    }

    [Fact(DisplayName = "Given products with different prices When getting all Then can order by price")]
    public async Task GetAll_WithProducts_SupportsOrdering()
    {
        await using var context = CreateContext();
        var repo = new ProductRepository(context);
        await repo.CreateAsync(BuildProduct(price: 300m));
        await repo.CreateAsync(BuildProduct(price: 100m));
        await repo.CreateAsync(BuildProduct(price: 200m));

        var result = repo.GetAll().OrderBy(p => p.Price).ToList();

        result[0].Price.Should().Be(100m);
        result[1].Price.Should().Be(200m);
        result[2].Price.Should().Be(300m);
    }
}
