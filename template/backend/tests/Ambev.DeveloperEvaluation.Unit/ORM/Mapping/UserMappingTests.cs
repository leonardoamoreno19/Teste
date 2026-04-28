using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.ORM.Mapping;

public class UserMappingTests
{
    private static Microsoft.EntityFrameworkCore.Metadata.IEntityType GetEntityType()
    {
        var options = new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var context = new DefaultContext(options);
        return context.Model.FindEntityType(typeof(User))!;
    }

    [Fact(DisplayName = "User entity is mapped to Users table")]
    public void User_TableName_IsUsers()
    {
        var entity = GetEntityType();
        entity.GetTableName().Should().Be("Users");
    }

    [Fact(DisplayName = "User Id is the primary key")]
    public void User_PrimaryKey_IsId()
    {
        var entity = GetEntityType();
        var pk = entity.FindPrimaryKey()!;
        pk.Properties.Single().Name.Should().Be("Id");
    }

    [Fact(DisplayName = "User Username is required with max length 50")]
    public void User_Username_IsRequiredMaxLength50()
    {
        var entity = GetEntityType();
        var prop = entity.FindProperty(nameof(User.Username))!;
        prop.IsNullable.Should().BeFalse();
        prop.GetMaxLength().Should().Be(50);
    }

    [Fact(DisplayName = "User Password is required with max length 100")]
    public void User_Password_IsRequiredMaxLength100()
    {
        var entity = GetEntityType();
        var prop = entity.FindProperty(nameof(User.Password))!;
        prop.IsNullable.Should().BeFalse();
        prop.GetMaxLength().Should().Be(100);
    }

    [Fact(DisplayName = "User Email is required with max length 100")]
    public void User_Email_IsRequiredMaxLength100()
    {
        var entity = GetEntityType();
        var prop = entity.FindProperty(nameof(User.Email))!;
        prop.IsNullable.Should().BeFalse();
        prop.GetMaxLength().Should().Be(100);
    }

    [Fact(DisplayName = "User Phone has max length 20")]
    public void User_Phone_MaxLength20()
    {
        var entity = GetEntityType();
        var prop = entity.FindProperty(nameof(User.Phone))!;
        prop.GetMaxLength().Should().Be(20);
    }

    [Fact(DisplayName = "User Status is stored as string")]
    public void User_Status_IsStoredAsString()
    {
        var entity = GetEntityType();
        var prop = entity.FindProperty(nameof(User.Status))!;
        prop.GetProviderClrType().Should().Be(typeof(string));
    }

    [Fact(DisplayName = "User Role is stored as string")]
    public void User_Role_IsStoredAsString()
    {
        var entity = GetEntityType();
        var prop = entity.FindProperty(nameof(User.Role))!;
        prop.GetProviderClrType().Should().Be(typeof(string));
    }
}
