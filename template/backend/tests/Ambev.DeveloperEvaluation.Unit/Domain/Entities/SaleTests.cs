using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

public class SaleTests
{
    [Theory(DisplayName = "Given quantity When adding item Then correct discount is applied")]
    [InlineData(1, 0.00)]
    [InlineData(3, 0.00)]
    [InlineData(4, 0.10)]
    [InlineData(9, 0.10)]
    [InlineData(10, 0.20)]
    [InlineData(20, 0.20)]
    public void AddItem_ValidQuantity_AppliesCorrectDiscount(int quantity, decimal expectedDiscount)
    {
        // Given
        var sale = new Sale { UserId = Guid.NewGuid() };
        var productId = Guid.NewGuid();
        const decimal unitPrice = 100m;

        // When
        sale.AddItem(productId, quantity, unitPrice);

        // Then
        sale.Items.Should().HaveCount(1);
        sale.Items[0].Discount.Should().Be(expectedDiscount);
    }

    [Theory(DisplayName = "Given quantity When adding item Then total amount is correctly calculated")]
    [InlineData(1, 100.00)]
    [InlineData(4, 360.00)]
    [InlineData(9, 810.00)]
    [InlineData(10, 800.00)]
    [InlineData(20, 1600.00)]
    public void AddItem_ValidQuantity_CalculatesTotalAmountCorrectly(int quantity, decimal expectedTotal)
    {
        // Given
        var sale = new Sale { UserId = Guid.NewGuid() };
        const decimal unitPrice = 100m;

        // When
        sale.AddItem(Guid.NewGuid(), quantity, unitPrice);

        // Then
        sale.Items[0].TotalAmount.Should().Be(expectedTotal);
    }

    [Fact(DisplayName = "Given quantity over 20 When adding item Then throws DomainException")]
    public void AddItem_Quantity21_ThrowsDomainException()
    {
        // Given
        var sale = new Sale { UserId = Guid.NewGuid() };

        // When
        var act = () => sale.AddItem(Guid.NewGuid(), 21, 100m);

        // Then
        act.Should().Throw<DomainException>()
            .WithMessage("*20*");
    }

    [Fact(DisplayName = "Given multiple items When added to sale Then total amount is sum of all items")]
    public void AddItem_MultipleItems_TotalAmountIsSumOfAllItems()
    {
        // Given
        var sale = new Sale { UserId = Guid.NewGuid() };

        // When
        sale.AddItem(Guid.NewGuid(), 2, 50m);   // 2 * 50 * 1.00 = 100
        sale.AddItem(Guid.NewGuid(), 4, 100m);  // 4 * 100 * 0.90 = 360
        sale.AddItem(Guid.NewGuid(), 10, 200m); // 10 * 200 * 0.80 = 1600

        // Then
        sale.TotalAmount.Should().Be(2060m);
        sale.Items.Should().HaveCount(3);
    }

    [Fact(DisplayName = "Given sale When cancelled Then IsCancelled is true and UpdatedAt is set")]
    public void Cancel_WhenCalled_SetsIsCancelledAndUpdatedAt()
    {
        // Given
        var sale = new Sale { UserId = Guid.NewGuid() };

        // When
        sale.Cancel();

        // Then
        sale.IsCancelled.Should().BeTrue();
        sale.UpdatedAt.Should().NotBeNull();
    }
}
