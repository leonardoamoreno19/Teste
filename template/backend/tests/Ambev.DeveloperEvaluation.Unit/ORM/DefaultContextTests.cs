using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.ORM;

public class DefaultContextTests
{
    private static DefaultContext CreateContext() =>
        new(new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact(DisplayName = "DefaultContext exposes Users DbSet")]
    public void DefaultContext_HasUsersDbSet()
    {
        using var context = CreateContext();
        context.Users.Should().NotBeNull();
    }

    [Fact(DisplayName = "DefaultContext exposes Products DbSet")]
    public void DefaultContext_HasProductsDbSet()
    {
        using var context = CreateContext();
        context.Products.Should().NotBeNull();
    }

    [Fact(DisplayName = "DefaultContext exposes Sales DbSet")]
    public void DefaultContext_HasSalesDbSet()
    {
        using var context = CreateContext();
        context.Sales.Should().NotBeNull();
    }

    [Fact(DisplayName = "DefaultContext exposes SaleItems DbSet")]
    public void DefaultContext_HasSaleItemsDbSet()
    {
        using var context = CreateContext();
        context.SaleItems.Should().NotBeNull();
    }

    [Fact(DisplayName = "DefaultContext applies all entity configurations from assembly")]
    public void DefaultContext_ModelContainsAllEntities()
    {
        using var context = CreateContext();
        var entityTypes = context.Model.GetEntityTypes().Select(e => e.ClrType).ToList();

        entityTypes.Should().Contain(typeof(User));
        entityTypes.Should().Contain(typeof(Product));
        entityTypes.Should().Contain(typeof(Sale));
        entityTypes.Should().Contain(typeof(SaleItem));
    }
}
