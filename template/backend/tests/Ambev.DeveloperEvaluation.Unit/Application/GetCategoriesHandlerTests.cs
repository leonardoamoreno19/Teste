using Ambev.DeveloperEvaluation.Application.Products.GetCategories;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class GetCategoriesHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly GetCategoriesHandler _handler;

    public GetCategoriesHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _handler = new GetCategoriesHandler(_productRepository);
    }

    [Fact(DisplayName = "Given products with categories When getting categories Then returns distinct list")]
    public async Task Handle_WithCategories_ReturnsCategories()
    {
        // Given
        var categories = new List<string> { "electronics", "clothing", "books" };
        _productRepository.GetCategoriesAsync(Arg.Any<CancellationToken>()).Returns(categories);

        // When
        var result = await _handler.Handle(new GetCategoriesQuery(), CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().Contain("electronics");
        await _productRepository.Received(1).GetCategoriesAsync(Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given no products When getting categories Then returns empty list")]
    public async Task Handle_NoProducts_ReturnsEmptyList()
    {
        // Given
        _productRepository.GetCategoriesAsync(Arg.Any<CancellationToken>()).Returns(new List<string>());

        // When
        var result = await _handler.Handle(new GetCategoriesQuery(), CancellationToken.None);

        // Then
        result.Should().BeEmpty();
    }
}
