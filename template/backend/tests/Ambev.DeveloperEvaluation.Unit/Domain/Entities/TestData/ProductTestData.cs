using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

public static class ProductTestData
{
    private static readonly Faker<Product> ProductFaker = new Faker<Product>()
        .RuleFor(p => p.Title, f => f.Commerce.ProductName())
        .RuleFor(p => p.Price, f => f.Random.Decimal(1m, 1000m))
        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
        .RuleFor(p => p.Category, f => f.Commerce.Department())
        .RuleFor(p => p.Image, f => f.Internet.Url())
        .RuleFor(p => p.Rating, f => new ProductRating { Rate = f.Random.Decimal(0m, 5m), Count = f.Random.Int(0, 500) });

    public static Product GenerateValidProduct() => ProductFaker.Generate();

    public static string GenerateLongTitle() => new Faker().Random.String2(201);

    public static string GenerateLongCategory() => new Faker().Random.String2(101);

    public static string GenerateLongDescription() => new Faker().Random.String2(2001);

    public static string GenerateLongImage() => new Faker().Random.String2(501);
}
