using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

public class SaleItemTests
{
    [Fact(DisplayName = "Given new sale item When created Then IsCancelled defaults to false")]
    public void Given_NewSaleItem_When_Created_Then_IsCancelledIsFalse()
    {
        // Arrange / Act
        var item = new SaleItem();

        // Assert
        item.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Given sale item When IsCancelled set to true Then reflects cancelled state")]
    public void Given_SaleItem_When_Cancelled_Then_IsCancelledIsTrue()
    {
        // Arrange
        var item = new SaleItem { ProductId = Guid.NewGuid(), Quantity = 2, UnitPrice = 50m };

        // Act
        item.IsCancelled = true;

        // Assert
        item.IsCancelled.Should().BeTrue();
    }

    [Fact(DisplayName = "Given sale item When fields set Then properties hold expected values")]
    public void Given_SaleItem_When_FieldsSet_Then_PropertiesAreCorrect()
    {
        // Arrange
        var saleId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        // Act
        var item = new SaleItem
        {
            SaleId = saleId,
            ProductId = productId,
            Quantity = 5,
            UnitPrice = 100m,
            Discount = 0.10m,
            TotalAmount = 450m
        };

        // Assert
        item.SaleId.Should().Be(saleId);
        item.ProductId.Should().Be(productId);
        item.Quantity.Should().Be(5);
        item.UnitPrice.Should().Be(100m);
        item.Discount.Should().Be(0.10m);
        item.TotalAmount.Should().Be(450m);
        item.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Given sale item with zero discount When total calculated manually Then matches expected")]
    public void Given_SaleItemNoDiscount_When_CheckingTotal_Then_TotalIsQuantityTimesPrice()
    {
        // Arrange
        var item = new SaleItem
        {
            Quantity = 3,
            UnitPrice = 100m,
            Discount = 0m,
            TotalAmount = 300m
        };

        // Act / Assert
        item.TotalAmount.Should().Be(item.Quantity * item.UnitPrice * (1 - item.Discount));
    }
}
