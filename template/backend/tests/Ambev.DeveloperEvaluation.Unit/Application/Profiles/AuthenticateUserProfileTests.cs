using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

public class AuthenticateUserProfileTests
{
    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<AuthenticateUserProfile>()).CreateMapper();

    [Fact(DisplayName = "AuthenticateUserProfile configuration is valid")]
    public void Configuration_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<AuthenticateUserProfile>());
        config.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "Given User When mapping to AuthenticateUserResult Then Id is mapped")]
    public void Map_User_To_Result_MapsId()
    {
        var mapper = CreateMapper();
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Phone = "+1234567890", Role = UserRole.Customer };

        var result = mapper.Map<AuthenticateUserResult>(user);

        result.Id.Should().Be(user.Id);
    }

    [Fact(DisplayName = "Given User When mapping to AuthenticateUserResult Then Email is mapped")]
    public void Map_User_To_Result_MapsEmail()
    {
        var mapper = CreateMapper();
        var user = new User { Id = Guid.NewGuid(), Email = "test@example.com", Phone = "+1234567890", Role = UserRole.Customer };

        var result = mapper.Map<AuthenticateUserResult>(user);

        result.Email.Should().Be("test@example.com");
    }

    [Fact(DisplayName = "Given User When mapping to AuthenticateUserResult Then Phone is mapped")]
    public void Map_User_To_Result_MapsPhone()
    {
        var mapper = CreateMapper();
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Phone = "+5511999999999", Role = UserRole.Customer };

        var result = mapper.Map<AuthenticateUserResult>(user);

        result.Phone.Should().Be("+5511999999999");
    }

    [Fact(DisplayName = "Given User with Admin role When mapping Then Role is mapped as string 'Admin'")]
    public void Map_User_To_Result_MapsRoleAsString()
    {
        var mapper = CreateMapper();
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Phone = "+1234567890", Role = UserRole.Admin };

        var result = mapper.Map<AuthenticateUserResult>(user);

        result.Role.Should().Be("Admin");
    }

    [Fact(DisplayName = "Given User When mapping to AuthenticateUserResult Then Token is empty (ignored)")]
    public void Map_User_To_Result_TokenIsIgnoredAndEmpty()
    {
        var mapper = CreateMapper();
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Phone = "+1234567890", Role = UserRole.Customer };

        var result = mapper.Map<AuthenticateUserResult>(user);

        result.Token.Should().BeEmpty();
    }

    [Fact(DisplayName = "Given User with Username When mapping Then Name maps from Username")]
    public void Map_User_To_Result_MapsUsernameToName()
    {
        var mapper = CreateMapper();
        var user = new User { Id = Guid.NewGuid(), Username = "johndoe", Email = "a@b.com", Phone = "+1234567890", Role = UserRole.Customer };

        var result = mapper.Map<AuthenticateUserResult>(user);

        result.Name.Should().Be("johndoe");
    }

    [Fact(DisplayName = "Given User with Customer role When mapping Then Role is mapped as string 'Customer'")]
    public void Map_User_To_Result_MapsCustomerRoleAsString()
    {
        var mapper = CreateMapper();
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Phone = "+1234567890", Role = UserRole.Customer };

        var result = mapper.Map<AuthenticateUserResult>(user);

        result.Role.Should().Be("Customer");
    }
}
