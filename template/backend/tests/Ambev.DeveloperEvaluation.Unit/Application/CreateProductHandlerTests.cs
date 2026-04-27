using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Ambev.DeveloperEvaluation.Unit.Application.TestData;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class CreateProductHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new CreateProductHandler(_productRepository, _mapper);
    }

    [Fact(DisplayName = "Given valid command When creating product Then returns success result")]
    public async Task Handle_ValidCommand_CreatesProductAndReturnsResult()
    {
        // Given
        var command = CreateProductHandlerTestData.GenerateValidCommand();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Title = command.Title,
            Price = command.Price,
            Category = command.Category,
            Rating = new ProductRating { Rate = command.RatingRate, Count = command.RatingCount }
        };
        var result = new CreateProductResult { Id = product.Id, Title = product.Title };

        _mapper.Map<Product>(command).Returns(product);
        _mapper.Map<CreateProductResult>(product).Returns(result);
        _productRepository.CreateAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>()).Returns(product);

        // When
        var createResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createResult.Should().NotBeNull();
        createResult.Id.Should().Be(product.Id);
        await _productRepository.Received(1).CreateAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given command with empty title When creating product Then throws validation exception")]
    public async Task Handle_EmptyTitle_ThrowsValidationException()
    {
        // Given
        var command = new CreateProductCommand { Price = 10m, Category = "test" }; // Title is empty

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    [Fact(DisplayName = "Given command with zero price When creating product Then throws validation exception")]
    public async Task Handle_ZeroPrice_ThrowsValidationException()
    {
        // Given
        var command = new CreateProductCommand { Title = "Test", Price = 0m, Category = "test" };

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    [Fact(DisplayName = "Given valid command When creating product Then rating is correctly mapped")]
    public async Task Handle_ValidCommand_RatingMappedCorrectly()
    {
        // Given
        var command = CreateProductHandlerTestData.GenerateValidCommand();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Title = command.Title,
            Price = command.Price,
            Category = command.Category,
            Rating = new ProductRating { Rate = command.RatingRate, Count = command.RatingCount }
        };
        var result = new CreateProductResult
        {
            Id = product.Id,
            RatingRate = command.RatingRate,
            RatingCount = command.RatingCount
        };

        _mapper.Map<Product>(command).Returns(product);
        _mapper.Map<CreateProductResult>(product).Returns(result);
        _productRepository.CreateAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>()).Returns(product);

        // When
        var createResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createResult.RatingRate.Should().Be(command.RatingRate);
        createResult.RatingCount.Should().Be(command.RatingCount);
    }
}
