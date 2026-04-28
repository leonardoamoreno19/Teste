using Ambev.DeveloperEvaluation.Application.Products.ListProducts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class ListProductsHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly ListProductsHandler _handler;

    public ListProductsHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _handler = new ListProductsHandler(_productRepository);
    }

    [Fact(DisplayName = "Given no category filter When listing products Then calls GetAll")]
    public async Task Handle_NoCategoryFilter_CallsGetAll()
    {
        // Given
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), Title = "Product A", Price = 10m, Category = "cat1" },
            new() { Id = Guid.NewGuid(), Title = "Product B", Price = 20m, Category = "cat2" }
        }.AsQueryable();

        _productRepository.GetAll().Returns(products);
        var query = new ListProductsQuery(null);

        // When
        var result = await _handler.Handle(query, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        _productRepository.Received(1).GetAll();
        _productRepository.DidNotReceive().GetByCategory(Arg.Any<string>());
    }

    [Fact(DisplayName = "Given category filter When listing products Then calls GetByCategory")]
    public async Task Handle_WithCategoryFilter_CallsGetByCategory()
    {
        // Given
        const string category = "electronics";
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), Title = "Laptop", Price = 999m, Category = category }
        }.AsQueryable();

        _productRepository.GetByCategory(category).Returns(products);
        var query = new ListProductsQuery(category);

        // When
        var result = await _handler.Handle(query, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        _productRepository.Received(1).GetByCategory(category);
        _productRepository.DidNotReceive().GetAll();
    }

    [Fact(DisplayName = "Given empty category string When listing products Then calls GetAll")]
    public async Task Handle_EmptyCategory_CallsGetAll()
    {
        // Given
        _productRepository.GetAll().Returns(new List<Product>().AsQueryable());
        var query = new ListProductsQuery(string.Empty);

        // When
        var result = await _handler.Handle(query, CancellationToken.None);

        // Then
        _productRepository.Received(1).GetAll();
        _productRepository.DidNotReceive().GetByCategory(Arg.Any<string>());
    }

    [Fact(DisplayName = "Given no products exist When listing Then returns empty queryable")]
    public async Task Handle_NoProducts_ReturnsEmptyQueryable()
    {
        // Given
        _productRepository.GetAll().Returns(new List<Product>().AsQueryable());
        var query = new ListProductsQuery(null);

        // When
        var result = await _handler.Handle(query, CancellationToken.None);

        // Then
        result.Should().BeEmpty();
    }
}
