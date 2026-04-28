using Ambev.DeveloperEvaluation.Application.Products.GetProduct;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

public class GetProductProfileTests
{
    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<GetProductProfile>()).CreateMapper();

    [Fact(DisplayName = "GetProductProfile configuration is valid")]
    public void Configuration_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<GetProductProfile>());
        config.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "Given Product When mapping to GetProductResult Then all scalar fields are mapped")]
    public void Map_Product_To_Result_MapsScalarFields()
    {
        var mapper = CreateMapper();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Title = "Test Product",
            Price = 99.90m,
            Description = "A test product",
            Category = "electronics",
            Image = "https://img.test/p.jpg",
            Rating = new ProductRating { Rate = 4.5m, Count = 10 }
        };

        var result = mapper.Map<GetProductResult>(product);

        result.Id.Should().Be(product.Id);
        result.Title.Should().Be("Test Product");
        result.Price.Should().Be(99.90m);
        result.Description.Should().Be("A test product");
        result.Category.Should().Be("electronics");
        result.Image.Should().Be("https://img.test/p.jpg");
    }

    [Fact(DisplayName = "Given Product with Rating When mapping Then RatingRate maps from Rating.Rate")]
    public void Map_Product_To_Result_MapsRatingRate()
    {
        var mapper = CreateMapper();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Title = "P",
            Rating = new ProductRating { Rate = 4.7m, Count = 200 }
        };

        var result = mapper.Map<GetProductResult>(product);

        result.RatingRate.Should().Be(4.7m);
    }

    [Fact(DisplayName = "Given Product with Rating When mapping Then RatingCount maps from Rating.Count")]
    public void Map_Product_To_Result_MapsRatingCount()
    {
        var mapper = CreateMapper();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Title = "P",
            Rating = new ProductRating { Rate = 3.0m, Count = 42 }
        };

        var result = mapper.Map<GetProductResult>(product);

        result.RatingCount.Should().Be(42);
    }

    [Fact(DisplayName = "Given Product with zero Rating When mapping Then RatingRate and RatingCount are zero")]
    public void Map_Product_To_Result_ZeroRating_MapsZeroes()
    {
        var mapper = CreateMapper();
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Title = "P",
            Rating = new ProductRating { Rate = 0m, Count = 0 }
        };

        var result = mapper.Map<GetProductResult>(product);

        result.RatingRate.Should().Be(0m);
        result.RatingCount.Should().Be(0);
    }
}
