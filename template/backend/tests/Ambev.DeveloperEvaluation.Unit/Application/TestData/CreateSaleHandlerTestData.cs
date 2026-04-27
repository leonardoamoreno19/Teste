using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

public static class CreateSaleHandlerTestData
{
    private static readonly Faker<CreateSaleItemDto> itemFaker = new Faker<CreateSaleItemDto>()
        .RuleFor(i => i.ProductId, f => Guid.NewGuid())
        .RuleFor(i => i.Quantity, f => f.Random.Int(1, 9));

    private static readonly Faker<CreateSaleCommand> commandFaker = new Faker<CreateSaleCommand>()
        .RuleFor(s => s.UserId, f => Guid.NewGuid())
        .RuleFor(s => s.Date, f => f.Date.Recent())
        .RuleFor(s => s.Branch, f => f.Address.City())
        .RuleFor(s => s.Items, f => itemFaker.Generate(f.Random.Int(1, 3)));

    public static CreateSaleCommand GenerateValidCommand() => commandFaker.Generate();

    public static CreateSaleCommand GenerateCommandWithQuantity(int quantity)
    {
        return new CreateSaleCommand
        {
            UserId = Guid.NewGuid(),
            Date = DateTime.UtcNow,
            Branch = "Test Branch",
            Items = new List<CreateSaleItemDto>
            {
                new() { ProductId = Guid.NewGuid(), Quantity = quantity }
            }
        };
    }
}
