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

    [Fact(DisplayName = "Validation should fail when description exceeds maximum length")]
    public void Given_DescriptionTooLong_When_Validated_Then_ShouldReturnInvalid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();
        product.Description = ProductTestData.GenerateLongDescription();

        // Act
        var result = product.Validate();

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact(DisplayName = "Validation should fail when image URL exceeds maximum length")]
    public void Given_ImageTooLong_When_Validated_Then_ShouldReturnInvalid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();
        product.Image = ProductTestData.GenerateLongImage();

        // Act
        var result = product.Validate();

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact(DisplayName = "Given new product When created Then CreatedAt is set")]
    public void Given_NewProduct_When_Created_Then_CreatedAtIsSet()
    {
        // Arrange / Act
        var before = DateTime.UtcNow.AddSeconds(-1);
        var product = new Product();
        var after = DateTime.UtcNow.AddSeconds(1);

        // Assert
        Assert.InRange(product.CreatedAt, before, after);
    }

    [Fact(DisplayName = "Given product with rating When validated Then rating values are accessible")]
    public void Given_ProductWithRating_When_Validated_Then_RatingIsSet()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();

        // Act
        var result = product.Validate();

        // Assert
        Assert.True(result.IsValid);
        Assert.NotNull(product.Rating);
        Assert.InRange(product.Rating.Rate, 0m, 5m);
        Assert.True(product.Rating.Count >= 0);
    }
}
