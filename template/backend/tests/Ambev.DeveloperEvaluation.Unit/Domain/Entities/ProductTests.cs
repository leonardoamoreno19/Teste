using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

public class ProductTests
{
    [Fact(DisplayName = "Validation should pass for valid product data")]
    public void Given_ValidProductData_When_Validated_Then_ShouldReturnValid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();

        // Act
        var result = product.Validate();

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "Validation should fail for invalid product data")]
    public void Given_InvalidProductData_When_Validated_Then_ShouldReturnInvalid()
    {
        // Arrange
        var product = new Product
        {
            Title = "",    // Invalid: empty
            Price = 0m,    // Invalid: must be > 0
            Category = ""  // Invalid: empty
        };

        // Act
        var result = product.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }

    [Fact(DisplayName = "Validation should fail when title exceeds maximum length")]
    public void Given_TitleTooLong_When_Validated_Then_ShouldReturnInvalid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();
        product.Title = ProductTestData.GenerateLongTitle();

        // Act
        var result = product.Validate();

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact(DisplayName = "Validation should fail when category exceeds maximum length")]
    public void Given_CategoryTooLong_When_Validated_Then_ShouldReturnInvalid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();
        product.Category = ProductTestData.GenerateLongCategory();

        // Act
        var result = product.Validate();

        // Assert
        Assert.False(result.IsValid);
    }
}
