using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

public static class CreateProductHandlerTestData
{
    private static readonly Faker<CreateProductCommand> commandFaker = new Faker<CreateProductCommand>()
        .RuleFor(p => p.Title, f => f.Commerce.ProductName())
        .RuleFor(p => p.Price, f => f.Random.Decimal(1m, 1000m))
        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
        .RuleFor(p => p.Category, f => f.Commerce.Department())
        .RuleFor(p => p.Image, f => f.Internet.Url())
        .RuleFor(p => p.RatingRate, f => f.Random.Decimal(0m, 5m))
        .RuleFor(p => p.RatingCount, f => f.Random.Int(0, 500));

    public static CreateProductCommand GenerateValidCommand() => commandFaker.Generate();
}
