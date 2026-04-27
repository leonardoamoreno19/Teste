using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

public static class UpdateSaleHandlerTestData
{
    private static readonly Faker<CreateSaleItemDto> itemFaker = new Faker<CreateSaleItemDto>()
        .RuleFor(i => i.ProductId, f => Guid.NewGuid())
        .RuleFor(i => i.Quantity, f => f.Random.Int(1, 9));

    private static readonly Faker<UpdateSaleCommand> commandFaker = new Faker<UpdateSaleCommand>()
        .RuleFor(s => s.Id, f => Guid.NewGuid())
        .RuleFor(s => s.UserId, f => Guid.NewGuid())
        .RuleFor(s => s.Date, f => f.Date.Recent())
        .RuleFor(s => s.Branch, f => f.Address.City())
        .RuleFor(s => s.Items, f => itemFaker.Generate(f.Random.Int(1, 3)));

    public static UpdateSaleCommand GenerateValidCommand() => commandFaker.Generate();
}
