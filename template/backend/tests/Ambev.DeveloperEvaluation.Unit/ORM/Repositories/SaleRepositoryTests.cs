using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.ORM.Repositories;

public class SaleRepositoryTests
{
    private static DefaultContext CreateContext() =>
        new(new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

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

    [Fact(DisplayName = "Given valid sale When creating Then persists sale and items")]
    public async Task CreateAsync_ValidSale_PersistsSaleAndItems()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);
        var sale = BuildSale(itemCount: 2);

        var result = await repo.CreateAsync(sale);

        result.Id.Should().Be(sale.Id);
        context.Sales.Count().Should().Be(1);
        context.SaleItems.Count().Should().Be(2);
    }

    [Fact(DisplayName = "Given created sale When getting by ID Then returns sale with items eagerly loaded")]
    public async Task GetByIdAsync_ExistingSale_ReturnsSaleWithItems()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);
        var sale = BuildSale(itemCount: 3);
        await repo.CreateAsync(sale);

        var result = await repo.GetByIdAsync(sale.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(sale.Id);
        result.Items.Should().HaveCount(3);
    }

    [Fact(DisplayName = "Given unknown ID When getting by ID Then returns null")]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);

        var result = await repo.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given existing sale When updating branch Then persists new branch")]
    public async Task UpdateAsync_ChangedBranch_PersistsChange()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);
        var sale = BuildSale();
        await repo.CreateAsync(sale);

        sale.Branch = "New Branch";
        await repo.UpdateAsync(sale);

        var updated = await repo.GetByIdAsync(sale.Id);
        updated!.Branch.Should().Be("New Branch");
    }

    [Fact(DisplayName = "Given existing sale When cancelling Then persists IsCancelled true")]
    public async Task UpdateAsync_CancelledSale_PersistsCancellation()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);
        var sale = BuildSale();
        await repo.CreateAsync(sale);

        sale.Cancel();
        await repo.UpdateAsync(sale);

        var updated = await repo.GetByIdAsync(sale.Id);
        updated!.IsCancelled.Should().BeTrue();
        updated.UpdatedAt.Should().NotBeNull();
    }

    [Fact(DisplayName = "Given sale with item When cancelling item Then persists item IsCancelled")]
    public async Task UpdateAsync_CancelledItem_PersistsItemCancellation()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);
        var sale = BuildSale(itemCount: 1);
        var itemId = sale.Items[0].Id;
        await repo.CreateAsync(sale);

        var retrieved = await repo.GetByIdAsync(sale.Id);
        retrieved!.CancelItem(itemId);
        await repo.UpdateAsync(retrieved);

        var updated = await repo.GetByIdAsync(sale.Id);
        updated!.Items.First(i => i.Id == itemId).IsCancelled.Should().BeTrue();
    }

    [Fact(DisplayName = "Given existing sale When deleting Then returns true and removes sale and items")]
    public async Task DeleteAsync_ExistingSale_ReturnsTrueAndCascadesItems()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);
        var sale = BuildSale(itemCount: 2);
        await repo.CreateAsync(sale);

        var result = await repo.DeleteAsync(sale.Id);

        result.Should().BeTrue();
        context.Sales.Count().Should().Be(0);
        context.SaleItems.Count().Should().Be(0);
    }

    [Fact(DisplayName = "Given unknown ID When deleting Then returns false")]
    public async Task DeleteAsync_UnknownId_ReturnsFalse()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);

        var result = await repo.DeleteAsync(Guid.NewGuid());

        result.Should().BeFalse();
    }

    [Fact(DisplayName = "Given multiple sales When getting all Then returns all with items")]
    public async Task GetAll_WithSales_ReturnsAllWithItems()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);
        await repo.CreateAsync(BuildSale(itemCount: 1));
        await repo.CreateAsync(BuildSale(itemCount: 2));

        var result = repo.GetAll().ToList();

        result.Should().HaveCount(2);
        result.Sum(s => s.Items.Count).Should().Be(3);
    }

    [Fact(DisplayName = "Given empty database When getting all Then returns empty queryable")]
    public async Task GetAll_NoSales_ReturnsEmpty()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);

        var result = repo.GetAll().ToList();

        result.Should().BeEmpty();
    }

    [Fact(DisplayName = "Given sale with no items When getting by ID Then returns sale with empty items list")]
    public async Task GetByIdAsync_SaleWithNoItems_ReturnsEmptyItemsList()
    {
        await using var context = CreateContext();
        var repo = new SaleRepository(context);
        var sale = BuildSale(itemCount: 0);
        await repo.CreateAsync(sale);

        var result = await repo.GetByIdAsync(sale.Id);

        result.Should().NotBeNull();
        result!.Items.Should().BeEmpty();
    }
}
