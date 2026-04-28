using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

public class CreateSaleProfileTests
{
    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<CreateSaleProfile>()).CreateMapper();

    [Fact(DisplayName = "CreateSaleProfile configuration is valid")]
    public void Configuration_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<CreateSaleProfile>());
        config.AssertConfigurationIsValid();
    }

    // ── SaleItem → SaleItemResult ──────────────────────────────────────────────

    [Fact(DisplayName = "Given SaleItem When mapping to SaleItemResult Then all fields are mapped")]
    public void Map_SaleItem_To_SaleItemResult_MapsAllFields()
    {
        var mapper = CreateMapper();
        var item = new SaleItem
        {
            Id = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            Quantity = 5,
            UnitPrice = 20m,
            Discount = 0.10m,
            TotalAmount = 90m,
            IsCancelled = false
        };

        var result = mapper.Map<SaleItemResult>(item);

        result.ProductId.Should().Be(item.ProductId);
        result.Quantity.Should().Be(5);
        result.UnitPrice.Should().Be(20m);
        result.Discount.Should().Be(0.10m);
        result.TotalAmount.Should().Be(90m);
        result.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Given cancelled SaleItem When mapping to SaleItemResult Then IsCancelled is true")]
    public void Map_SaleItem_Cancelled_MapsIsCancelledTrue()
    {
        var mapper = CreateMapper();
        var item = new SaleItem { ProductId = Guid.NewGuid(), IsCancelled = true };

        var result = mapper.Map<SaleItemResult>(item);

        result.IsCancelled.Should().BeTrue();
    }

    // ── Sale → CreateSaleResult ────────────────────────────────────────────────

    [Fact(DisplayName = "Given Sale When mapping to CreateSaleResult Then scalar fields are mapped")]
    public void Map_Sale_To_CreateSaleResult_MapsScalarFields()
    {
        var mapper = CreateMapper();
        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Date = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            Branch = "Main Branch",
            IsCancelled = false
        };

        var result = mapper.Map<CreateSaleResult>(sale);

        result.Id.Should().Be(sale.Id);
        result.UserId.Should().Be(sale.UserId);
        result.Date.Should().Be(sale.Date);
        result.Branch.Should().Be("Main Branch");
        result.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Given Sale with items When mapping to CreateSaleResult Then TotalAmount reflects items sum")]
    public void Map_Sale_To_CreateSaleResult_TotalAmountFromItems()
    {
        var mapper = CreateMapper();
        var sale = new Sale { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "B" };
        sale.Items.Add(new SaleItem { ProductId = Guid.NewGuid(), Quantity = 2, UnitPrice = 50m, Discount = 0m, TotalAmount = 100m });
        sale.Items.Add(new SaleItem { ProductId = Guid.NewGuid(), Quantity = 3, UnitPrice = 30m, Discount = 0m, TotalAmount = 90m });

        var result = mapper.Map<CreateSaleResult>(sale);

        result.TotalAmount.Should().Be(190m);
    }

    [Fact(DisplayName = "Given Sale with items When mapping to CreateSaleResult Then items collection is mapped")]
    public void Map_Sale_To_CreateSaleResult_MapsItemsCollection()
    {
        var mapper = CreateMapper();
        var productId = Guid.NewGuid();
        var sale = new Sale { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "B" };
        sale.Items.Add(new SaleItem { ProductId = productId, Quantity = 4, UnitPrice = 25m, Discount = 0.10m, TotalAmount = 90m });

        var result = mapper.Map<CreateSaleResult>(sale);

        result.Items.Should().HaveCount(1);
        result.Items[0].ProductId.Should().Be(productId);
        result.Items[0].Quantity.Should().Be(4);
        result.Items[0].Discount.Should().Be(0.10m);
    }

    [Fact(DisplayName = "Given cancelled Sale When mapping to CreateSaleResult Then IsCancelled is true")]
    public void Map_Sale_Cancelled_To_CreateSaleResult_MapsIsCancelledTrue()
    {
        var mapper = CreateMapper();
        var sale = new Sale { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "B" };
        sale.Cancel();

        var result = mapper.Map<CreateSaleResult>(sale);

        result.IsCancelled.Should().BeTrue();
    }
}
