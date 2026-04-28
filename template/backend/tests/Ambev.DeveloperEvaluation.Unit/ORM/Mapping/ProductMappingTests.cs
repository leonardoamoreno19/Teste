using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.ValueObjects;
using Ambev.DeveloperEvaluation.ORM;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.ORM.Mapping;

public class ProductMappingTests
{
    private static DefaultContext CreateContext() =>
        new(new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static Microsoft.EntityFrameworkCore.Metadata.IEntityType GetEntityType()
    {
        using var context = CreateContext();
        return context.Model.FindEntityType(typeof(Product))!;
    }

    [Fact(DisplayName = "Product entity is mapped to Products table")]
    public void Product_TableName_IsProducts()
    {
        GetEntityType().GetTableName().Should().Be("Products");
    }

    [Fact(DisplayName = "Product Id is the primary key")]
    public void Product_PrimaryKey_IsId()
    {
        var pk = GetEntityType().FindPrimaryKey()!;
        pk.Properties.Single().Name.Should().Be("Id");
    }

    [Fact(DisplayName = "Product Title is required with max length 200")]
    public void Product_Title_IsRequiredMaxLength200()
    {
        var prop = GetEntityType().FindProperty(nameof(Product.Title))!;
        prop.IsNullable.Should().BeFalse();
        prop.GetMaxLength().Should().Be(200);
    }

    [Fact(DisplayName = "Product Price is required")]
    public void Product_Price_IsRequired()
    {
        var prop = GetEntityType().FindProperty(nameof(Product.Price))!;
        prop.IsNullable.Should().BeFalse();
    }

    [Fact(DisplayName = "Product Description has max length 2000")]
    public void Product_Description_MaxLength2000()
    {
        var prop = GetEntityType().FindProperty(nameof(Product.Description))!;
        prop.GetMaxLength().Should().Be(2000);
    }

    [Fact(DisplayName = "Product Category is required with max length 100")]
    public void Product_Category_IsRequiredMaxLength100()
    {
        var prop = GetEntityType().FindProperty(nameof(Product.Category))!;
        prop.IsNullable.Should().BeFalse();
        prop.GetMaxLength().Should().Be(100);
    }

    [Fact(DisplayName = "Product Image has max length 500")]
    public void Product_Image_MaxLength500()
    {
        var prop = GetEntityType().FindProperty(nameof(Product.Image))!;
        prop.GetMaxLength().Should().Be(500);
    }

    [Fact(DisplayName = "Product Rating is an owned entity")]
    public void Product_Rating_IsOwnedEntity()
    {
        using var context = CreateContext();
        var ownership = context.Model.FindEntityType(typeof(Product))!
            .GetNavigations()
            .FirstOrDefault(n => n.Name == "Rating");

        // Rating is owned — it has no navigation (it's a complex type / owned type)
        var ownedType = context.Model.GetEntityTypes()
            .FirstOrDefault(e => e.ClrType == typeof(ProductRating));

        ownedType.Should().NotBeNull();
        ownedType!.IsOwned().Should().BeTrue();
    }

    [Fact(DisplayName = "Product Rating Rate is mapped to RatingRate column")]
    public void Product_RatingRate_ColumnName_IsRatingRate()
    {
        using var context = CreateContext();
        var ownedType = context.Model.GetEntityTypes()
            .First(e => e.ClrType == typeof(ProductRating));
        var prop = ownedType.FindProperty("Rate")!;
        prop.GetColumnName().Should().Be("RatingRate");
    }

    [Fact(DisplayName = "Product Rating Count is mapped to RatingCount column")]
    public void Product_RatingCount_ColumnName_IsRatingCount()
    {
        using var context = CreateContext();
        var ownedType = context.Model.GetEntityTypes()
            .First(e => e.ClrType == typeof(ProductRating));
        var prop = ownedType.FindProperty("Count")!;
        prop.GetColumnName().Should().Be("RatingCount");
    }
}
