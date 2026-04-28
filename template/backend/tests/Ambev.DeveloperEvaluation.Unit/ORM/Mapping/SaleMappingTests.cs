using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.ORM.Mapping;

public class SaleMappingTests
{
    private static DefaultContext CreateContext() =>
        new(new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static Microsoft.EntityFrameworkCore.Metadata.IEntityType GetEntityType()
    {
        using var context = CreateContext();
        return context.Model.FindEntityType(typeof(Sale))!;
    }

    [Fact(DisplayName = "Sale entity is mapped to Sales table")]
    public void Sale_TableName_IsSales()
    {
        GetEntityType().GetTableName().Should().Be("Sales");
    }

    [Fact(DisplayName = "Sale Id is the primary key")]
    public void Sale_PrimaryKey_IsId()
    {
        var pk = GetEntityType().FindPrimaryKey()!;
        pk.Properties.Single().Name.Should().Be("Id");
    }

    [Fact(DisplayName = "Sale Branch is required with max length 100")]
    public void Sale_Branch_IsRequiredMaxLength100()
    {
        var prop = GetEntityType().FindProperty(nameof(Sale.Branch))!;
        prop.IsNullable.Should().BeFalse();
        prop.GetMaxLength().Should().Be(100);
    }

    [Fact(DisplayName = "Sale IsCancelled is required")]
    public void Sale_IsCancelled_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(Sale.IsCancelled))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "Sale CreatedAt is required")]
    public void Sale_CreatedAt_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(Sale.CreatedAt))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "Sale TotalAmount is not mapped to the database")]
    public void Sale_TotalAmount_IsIgnored()
    {
        var prop = GetEntityType().FindProperty(nameof(Sale.TotalAmount));
        prop.Should().BeNull();
    }

    [Fact(DisplayName = "Sale has a one-to-many relationship with SaleItems")]
    public void Sale_HasMany_SaleItems()
    {
        var navigation = GetEntityType().GetNavigations()
            .FirstOrDefault(n => n.Name == nameof(Sale.Items));

        navigation.Should().NotBeNull();
        navigation!.IsCollection.Should().BeTrue();
    }

    [Fact(DisplayName = "Sale Items navigation has cascade delete")]
    public void Sale_Items_HasCascadeDelete()
    {
        using var context = CreateContext();
        var saleEntity = context.Model.FindEntityType(typeof(Sale))!;
        var fk = context.Model.FindEntityType(typeof(SaleItem))!
            .GetForeignKeys()
            .First(f => f.PrincipalEntityType == saleEntity);

        fk.DeleteBehavior.Should().Be(DeleteBehavior.Cascade);
    }
}
