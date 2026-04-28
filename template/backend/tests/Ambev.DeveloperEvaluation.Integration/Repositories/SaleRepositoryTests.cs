using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Integration.Common;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Repositories;

public class SaleRepositoryTests
{
    private static Sale BuildSale(int itemCount = 1)
    {
        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Date = DateTime.UtcNow,
            Branch = "Test Branch"
        };

        for (var i = 0; i < itemCount; i++)
        {
            sale.Items.Add(new SaleItem
            {
                Id = Guid.NewGuid(),
                SaleId = sale.Id,
                ProductId = Guid.NewGuid(),
                Quantity = 2,
                UnitPrice = 50m,
                Discount = 0m,
                TotalAmount = 100m
            });
        }

        return sale;
    }

    [Fact(DisplayName = "Given valid sale When creating Then persists sale with items")]
    public async Task CreateAsync_ValidSale_PersistsSaleWithItems()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new SaleRepository(context);
        var sale = BuildSale(itemCount: 2);

        // When
        var result = await repo.CreateAsync(sale);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        context.Sales.Count().Should().Be(1);
        context.SaleItems.Count().Should().Be(2);
    }

    [Fact(DisplayName = "Given existing sale ID When getting by ID Then returns sale with items")]
    public async Task GetByIdAsync_ExistingId_ReturnsSaleWithItems()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new SaleRepository(context);
        var sale = BuildSale(itemCount: 3);
        await repo.CreateAsync(sale);

        // When
        var result = await repo.GetByIdAsync(sale.Id);

        // Then
        result.Should().NotBeNull();
        result!.Id.Should().Be(sale.Id);
        result.Items.Should().HaveCount(3);
    }

    [Fact(DisplayName = "Given non-existent sale ID When getting by ID Then returns null")]
    public async Task GetByIdAsync_NonExistentId_ReturnsNull()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new SaleRepository(context);

        // When
        var result = await repo.GetByIdAsync(Guid.NewGuid());

        // Then
        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given existing sale When updating Then persists changes")]
    public async Task UpdateAsync_ExistingSale_PersistsChanges()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new SaleRepository(context);
        var sale = BuildSale();
        await repo.CreateAsync(sale);

        sale.Branch = "Updated Branch";
        sale.Cancel();

        // When
        var result = await repo.UpdateAsync(sale);

        // Then
        result.Branch.Should().Be("Updated Branch");
        result.IsCancelled.Should().BeTrue();
        var persisted = await repo.GetByIdAsync(sale.Id);
        persisted!.Branch.Should().Be("Updated Branch");
        persisted.IsCancelled.Should().BeTrue();
    }

    [Fact(DisplayName = "Given existing sale When deleting Then removes sale and items")]
    public async Task DeleteAsync_ExistingSale_RemovesSaleAndItems()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new SaleRepository(context);
        var sale = BuildSale(itemCount: 2);
        await repo.CreateAsync(sale);

        // When
        var result = await repo.DeleteAsync(sale.Id);

        // Then
        result.Should().BeTrue();
        context.Sales.Count().Should().Be(0);
        context.SaleItems.Count().Should().Be(0);
    }

    [Fact(DisplayName = "Given non-existent sale When deleting Then returns false")]
    public async Task DeleteAsync_NonExistentSale_ReturnsFalse()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new SaleRepository(context);

        // When
        var result = await repo.DeleteAsync(Guid.NewGuid());

        // Then
        result.Should().BeFalse();
    }

    [Fact(DisplayName = "Given multiple sales When getting all Then returns all with items")]
    public async Task GetAll_WithSales_ReturnsAllWithItems()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new SaleRepository(context);
        await repo.CreateAsync(BuildSale(itemCount: 1));
        await repo.CreateAsync(BuildSale(itemCount: 2));

        // When
        var result = repo.GetAll().ToList();

        // Then
        result.Should().HaveCount(2);
        result.Sum(s => s.Items.Count).Should().Be(3);
    }

    [Fact(DisplayName = "Given sale with cancelled item When updating Then persists item cancellation")]
    public async Task UpdateAsync_SaleWithCancelledItem_PersistsCancellation()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new SaleRepository(context);
        var sale = BuildSale(itemCount: 1);
        var itemId = sale.Items[0].Id;
        await repo.CreateAsync(sale);

        var retrieved = await repo.GetByIdAsync(sale.Id);
        retrieved!.CancelItem(itemId);

        // When
        await repo.UpdateAsync(retrieved);
        var updated = await repo.GetByIdAsync(sale.Id);

        // Then
        updated!.Items.First(i => i.Id == itemId).IsCancelled.Should().BeTrue();
    }
}
