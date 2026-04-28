using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.ORM.Mapping;

public class SaleItemMappingTests
{
    private static Microsoft.EntityFrameworkCore.Metadata.IEntityType GetEntityType()
    {
        var options = new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var context = new DefaultContext(options);
        return context.Model.FindEntityType(typeof(SaleItem))!;
    }

    [Fact(DisplayName = "SaleItem entity is mapped to SaleItems table")]
    public void SaleItem_TableName_IsSaleItems()
    {
        GetEntityType().GetTableName().Should().Be("SaleItems");
    }

    [Fact(DisplayName = "SaleItem Id is the primary key")]
    public void SaleItem_PrimaryKey_IsId()
    {
        var pk = GetEntityType().FindPrimaryKey()!;
        pk.Properties.Single().Name.Should().Be("Id");
    }

    [Fact(DisplayName = "SaleItem SaleId is required")]
    public void SaleItem_SaleId_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(SaleItem.SaleId))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "SaleItem ProductId is required")]
    public void SaleItem_ProductId_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(SaleItem.ProductId))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "SaleItem Quantity is required")]
    public void SaleItem_Quantity_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(SaleItem.Quantity))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "SaleItem UnitPrice is required")]
    public void SaleItem_UnitPrice_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(SaleItem.UnitPrice))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "SaleItem Discount is required")]
    public void SaleItem_Discount_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(SaleItem.Discount))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "SaleItem TotalAmount is required")]
    public void SaleItem_TotalAmount_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(SaleItem.TotalAmount))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "SaleItem IsCancelled is required")]
    public void SaleItem_IsCancelled_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(SaleItem.IsCancelled))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "SaleItem has a foreign key to Sale")]
    public void SaleItem_HasForeignKey_ToSale()
    {
        var fk = GetEntityType().GetForeignKeys().FirstOrDefault();
        fk.Should().NotBeNull();
        fk!.Properties.Single().Name.Should().Be(nameof(SaleItem.SaleId));
    }
}
