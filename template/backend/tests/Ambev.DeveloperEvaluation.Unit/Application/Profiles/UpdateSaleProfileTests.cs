using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

public class UpdateSaleProfileTests
{
    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<UpdateSaleProfile>()).CreateMapper();

    [Fact(DisplayName = "UpdateSaleProfile configuration is valid")]
    public void Configuration_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<UpdateSaleProfile>());
        config.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "Given Sale When mapping to UpdateSaleResult Then scalar fields are mapped")]
    public void Map_Sale_To_UpdateSaleResult_MapsScalarFields()
    {
        var mapper = CreateMapper();
        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Date = new DateTime(2026, 2, 20, 0, 0, 0, DateTimeKind.Utc),
            Branch = "South Branch",
            IsCancelled = false
        };

        var result = mapper.Map<UpdateSaleResult>(sale);

        result.Id.Should().Be(sale.Id);
        result.UserId.Should().Be(sale.UserId);
        result.Date.Should().Be(sale.Date);
        result.Branch.Should().Be("South Branch");
        result.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Given Sale with items When mapping to UpdateSaleResult Then items are mapped")]
    public void Map_Sale_To_UpdateSaleResult_MapsItemsCollection()
    {
        var mapper = CreateMapper();
        var sale = new Sale { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "B" };
        var pid = Guid.NewGuid();
        sale.Items.Add(new SaleItem { ProductId = pid, Quantity = 3, UnitPrice = 40m, Discount = 0.10m, TotalAmount = 108m });

        var result = mapper.Map<UpdateSaleResult>(sale);

        result.Items.Should().HaveCount(1);
        result.Items[0].ProductId.Should().Be(pid);
        result.Items[0].Quantity.Should().Be(3);
        result.Items[0].Discount.Should().Be(0.10m);
    }

    [Fact(DisplayName = "Given SaleItem When mapping to SaleItemResult Then all fields are mapped")]
    public void Map_SaleItem_To_SaleItemResult_MapsAllFields()
    {
        var mapper = CreateMapper();
        var item = new SaleItem
        {
            ProductId = Guid.NewGuid(),
            Quantity = 7,
            UnitPrice = 12m,
            Discount = 0.10m,
            TotalAmount = 75.6m,
            IsCancelled = false
        };

        var result = mapper.Map<SaleItemResult>(item);

        result.ProductId.Should().Be(item.ProductId);
        result.Quantity.Should().Be(7);
        result.UnitPrice.Should().Be(12m);
        result.Discount.Should().Be(0.10m);
        result.TotalAmount.Should().Be(75.6m);
        result.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Given cancelled Sale When mapping to UpdateSaleResult Then IsCancelled is true")]
    public void Map_Sale_Cancelled_MapsIsCancelledTrue()
    {
        var mapper = CreateMapper();
        var sale = new Sale { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "B" };
        sale.Cancel();

        var result = mapper.Map<UpdateSaleResult>(sale);

        result.IsCancelled.Should().BeTrue();
    }

    [Fact(DisplayName = "Given Sale with items When mapping to UpdateSaleResult Then TotalAmount reflects items sum")]
    public void Map_Sale_To_UpdateSaleResult_TotalAmountFromItems()
    {
        var mapper = CreateMapper();
        var sale = new Sale { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Branch = "B" };
        sale.Items.Add(new SaleItem { ProductId = Guid.NewGuid(), Quantity = 2, UnitPrice = 100m, Discount = 0m, TotalAmount = 200m });

        var result = mapper.Map<UpdateSaleResult>(sale);

        result.TotalAmount.Should().Be(200m);
    }
}
