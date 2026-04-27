using Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Application.TestData;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class UpdateProductHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly UpdateProductHandler _handler;

    public UpdateProductHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new UpdateProductHandler(_productRepository, _mapper);
    }

    [Fact(DisplayName = "Given valid command When updating product Then returns updated result")]
    public async Task Handle_ValidCommand_ReturnsUpdatedResult()
    {
        // Given
        var command = UpdateProductHandlerTestData.GenerateValidCommand();
        var existingProduct = new Product { Id = command.Id, Title = "Old Title", Price = 1m, Category = "old" };
        var updatedProduct = new Product { Id = command.Id, Title = command.Title, Price = command.Price, Category = command.Category };
        var result = new UpdateProductResult { Id = command.Id, Title = command.Title };

        _productRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingProduct);
        _productRepository.UpdateAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>()).Returns(updatedProduct);
        _mapper.Map<UpdateProductResult>(updatedProduct).Returns(result);

        // When
        var updateResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        updateResult.Should().NotBeNull();
        updateResult.Id.Should().Be(command.Id);
        await _productRepository.Received(1).UpdateAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given non-existent product ID When updating product Then throws KeyNotFoundException")]
    public async Task Handle_NonExistentProduct_ThrowsKeyNotFoundException()
    {
        // Given
        var command = UpdateProductHandlerTestData.GenerateValidCommand();

        _productRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).ReturnsNull();

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact(DisplayName = "Given command with empty title When updating product Then throws ValidationException")]
    public async Task Handle_EmptyTitle_ThrowsValidationException()
    {
        // Given
        var command = new UpdateProductCommand { Id = Guid.NewGuid(), Price = 10m, Category = "test" };

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    [Fact(DisplayName = "Given valid command When updating product Then product fields are updated before save")]
    public async Task Handle_ValidCommand_UpdatesProductFields()
    {
        // Given
        var command = UpdateProductHandlerTestData.GenerateValidCommand();
        var existingProduct = new Product { Id = command.Id, Title = "Old Title", Price = 1m, Category = "old" };

        Product? capturedProduct = null;
        _productRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingProduct);
        _productRepository.UpdateAsync(Arg.Do<Product>(p => capturedProduct = p), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<Product>());
        _mapper.Map<UpdateProductResult>(Arg.Any<Product>()).Returns(new UpdateProductResult());

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        capturedProduct.Should().NotBeNull();
        capturedProduct!.Title.Should().Be(command.Title);
        capturedProduct.Price.Should().Be(command.Price);
        capturedProduct.Category.Should().Be(command.Category);
    }
}
