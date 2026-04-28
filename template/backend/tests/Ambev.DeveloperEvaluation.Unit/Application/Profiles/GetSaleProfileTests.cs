using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

public class GetSaleProfileTests
{
    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<GetSaleProfile>()).CreateMapper();

    [Fact(DisplayName = "GetSaleProfile configuration is valid")]
    public void Configuration_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<GetSaleProfile>());
        config.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "Given Sale When mapping to GetSaleResult Then scalar fields are mapped")]
    public void Map_Sale_To_GetSaleResult_MapsScalarFields()
    {
        var mapper = CreateMapper();
        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Date = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc),
            Branch = "North Branch",
            IsCancelled = false
        };

        var result = mapper.Map<GetSaleResult>(sale);

        result.Id.Should().Be(sale.Id);
        result.UserId.Should().Be(sale.UserId);
        result.Date.Should().Be(sale.Date);
        result.Branch.Should().Be("North Branch");
        result.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Given Sale with items When mapping to GetSaleResult Then items are mapped")]
    public void Map_Sale_To_GetSaleResult_MapsItemsCollection()
    {
        var mapper = CreateMapper();
        var sale = new Sale { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "B" };
        var pid1 = Guid.NewGuid();
        var pid2 = Guid.NewGuid();
        sale.Items.Add(new SaleItem { ProductId = pid1, Quantity = 2, UnitPrice = 10m, Discount = 0m, TotalAmount = 20m });
        sale.Items.Add(new SaleItem { ProductId = pid2, Quantity = 5, UnitPrice = 8m, Discount = 0.10m, TotalAmount = 36m });

        var result = mapper.Map<GetSaleResult>(sale);

        result.Items.Should().HaveCount(2);
        result.Items.Select(i => i.ProductId).Should().Contain(new[] { pid1, pid2 });
    }

    [Fact(DisplayName = "Given SaleItem When mapping to SaleItemResult Then all fields are mapped")]
    public void Map_SaleItem_To_SaleItemResult_MapsAllFields()
    {
        var mapper = CreateMapper();
        var item = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 10,
            UnitPrice = 15m,
            Discount = 0.20m,
            TotalAmount = 120m,
            IsCancelled = false
        };

        var result = mapper.Map<SaleItemResult>(item);

        result.ProductId.Should().Be(item.ProductId);
        result.Quantity.Should().Be(10);
        result.UnitPrice.Should().Be(15m);
        result.Discount.Should().Be(0.20m);
        result.TotalAmount.Should().Be(120m);
        result.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Given cancelled Sale When mapping to GetSaleResult Then IsCancelled is true")]
    public void Map_Sale_Cancelled_MapsIsCancelledTrue()
    {
        var mapper = CreateMapper();
        var sale = new Sale { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "B" };
        sale.Cancel();

        var result = mapper.Map<GetSaleResult>(sale);

        result.IsCancelled.Should().BeTrue();
    }

    [Fact(DisplayName = "Given Sale with items When mapping to GetSaleResult Then TotalAmount reflects items sum")]
    public void Map_Sale_To_GetSaleResult_TotalAmountFromItems()
    {
        var mapper = CreateMapper();
        var sale = new Sale { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "B" };
        sale.Items.Add(new SaleItem { ProductId = Guid.NewGuid(), Quantity = 1, UnitPrice = 50m, Discount = 0m, TotalAmount = 50m });
        sale.Items.Add(new SaleItem { ProductId = Guid.NewGuid(), Quantity = 1, UnitPrice = 30m, Discount = 0m, TotalAmount = 30m });

        var result = mapper.Map<GetSaleResult>(sale);

        result.TotalAmount.Should().Be(80m);
    }
}
