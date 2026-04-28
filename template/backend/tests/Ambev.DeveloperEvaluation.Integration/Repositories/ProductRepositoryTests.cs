using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Ambev.DeveloperEvaluation.Integration.Common;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Repositories;

public class ProductRepositoryTests
{
    private static Product BuildProduct(string category = "electronics") => new()
    {
        Id = Guid.NewGuid(),
        Title = "Test Product",
        Price = 99.90m,
        Description = "A test product",
        Category = category,
        Image = "https://img.test/p.jpg",
        Rating = new ProductRating { Rate = 4.5m, Count = 10 }
    };

    [Fact(DisplayName = "Given valid product When creating Then persists and returns product")]
    public async Task CreateAsync_ValidProduct_PersistsProduct()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);
        var product = BuildProduct();

        // When
        var result = await repo.CreateAsync(product);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(product.Id);
        context.Products.Count().Should().Be(1);
    }

    [Fact(DisplayName = "Given existing product ID When getting by ID Then returns product with rating")]
    public async Task GetByIdAsync_ExistingId_ReturnsProductWithRating()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);
        var product = BuildProduct();
        await repo.CreateAsync(product);

        // When
        var result = await repo.GetByIdAsync(product.Id);

        // Then
        result.Should().NotBeNull();
        result!.Id.Should().Be(product.Id);
        result.Title.Should().Be(product.Title);
        result.Rating.Rate.Should().Be(4.5m);
        result.Rating.Count.Should().Be(10);
    }

    [Fact(DisplayName = "Given non-existent product ID When getting by ID Then returns null")]
    public async Task GetByIdAsync_NonExistentId_ReturnsNull()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);

        // When
        var result = await repo.GetByIdAsync(Guid.NewGuid());

        // Then
        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given existing product When updating Then persists changes")]
    public async Task UpdateAsync_ExistingProduct_PersistsChanges()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);
        var product = BuildProduct();
        await repo.CreateAsync(product);

        product.Title = "Updated Title";
        product.Price = 199.90m;

        // When
        var result = await repo.UpdateAsync(product);

        // Then
        result.Title.Should().Be("Updated Title");
        result.Price.Should().Be(199.90m);
        var persisted = await repo.GetByIdAsync(product.Id);
        persisted!.Title.Should().Be("Updated Title");
    }

    [Fact(DisplayName = "Given existing product When deleting Then removes from database")]
    public async Task DeleteAsync_ExistingProduct_RemovesProduct()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);
        var product = BuildProduct();
        await repo.CreateAsync(product);

        // When
        var result = await repo.DeleteAsync(product.Id);

        // Then
        result.Should().BeTrue();
        context.Products.Count().Should().Be(0);
    }

    [Fact(DisplayName = "Given non-existent product When deleting Then returns false")]
    public async Task DeleteAsync_NonExistentProduct_ReturnsFalse()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);

        // When
        var result = await repo.DeleteAsync(Guid.NewGuid());

        // Then
        result.Should().BeFalse();
    }

    [Fact(DisplayName = "Given multiple products When getting all Then returns all")]
    public async Task GetAll_WithProducts_ReturnsAll()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);
        await repo.CreateAsync(BuildProduct("cat1"));
        await repo.CreateAsync(BuildProduct("cat2"));
        await repo.CreateAsync(BuildProduct("cat1"));

        // When
        var result = repo.GetAll().ToList();

        // Then
        result.Should().HaveCount(3);
    }

    [Fact(DisplayName = "Given products in different categories When filtering by category Then returns only matching")]
    public async Task GetByCategory_ExistingCategory_ReturnsFilteredProducts()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);
        await repo.CreateAsync(BuildProduct("electronics"));
        await repo.CreateAsync(BuildProduct("electronics"));
        await repo.CreateAsync(BuildProduct("clothing"));

        // When
        var result = repo.GetByCategory("electronics").ToList();

        // Then
        result.Should().HaveCount(2);
        result.All(p => p.Category == "electronics").Should().BeTrue();
    }

    [Fact(DisplayName = "Given products in multiple categories When getting categories Then returns distinct list")]
    public async Task GetCategoriesAsync_WithProducts_ReturnsDistinctCategories()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);
        await repo.CreateAsync(BuildProduct("electronics"));
        await repo.CreateAsync(BuildProduct("electronics"));
        await repo.CreateAsync(BuildProduct("clothing"));
        await repo.CreateAsync(BuildProduct("books"));

        // When
        var result = (await repo.GetCategoriesAsync()).ToList();

        // Then
        result.Should().HaveCount(3);
        result.Should().Contain("electronics");
        result.Should().Contain("clothing");
        result.Should().Contain("books");
    }

    [Fact(DisplayName = "Given no products When getting categories Then returns empty list")]
    public async Task GetCategoriesAsync_NoProducts_ReturnsEmpty()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new ProductRepository(context);

        // When
        var result = await repo.GetCategoriesAsync();

        // Then
        result.Should().BeEmpty();
    }
}
