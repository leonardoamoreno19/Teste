using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

public class CreateUserProfileTests
{
    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<CreateUserProfile>()).CreateMapper();

    [Fact(DisplayName = "CreateUserProfile configuration is valid")]
    public void Configuration_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<CreateUserProfile>());
        config.AssertConfigurationIsValid();
    }

    // ── CreateUserCommand → User ───────────────────────────────────────────────

    [Fact(DisplayName = "Given CreateUserCommand When mapping to User Then all fields are mapped")]
    public void Map_CreateUserCommand_To_User_MapsAllFields()
    {
        var mapper = CreateMapper();
        var command = new CreateUserCommand
        {
            Username = "janedoe",
            Email = "jane@example.com",
            Phone = "+5511888888888",
            Password = "P@ssword1",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var user = mapper.Map<User>(command);

        user.Username.Should().Be("janedoe");
        user.Email.Should().Be("jane@example.com");
        user.Phone.Should().Be("+5511888888888");
        user.Password.Should().Be("P@ssword1");
        user.Role.Should().Be(UserRole.Customer);
        user.Status.Should().Be(UserStatus.Active);
    }

    [Fact(DisplayName = "Given CreateUserCommand with Admin role When mapping to User Then Role is Admin")]
    public void Map_CreateUserCommand_To_User_MapsAdminRole()
    {
        var mapper = CreateMapper();
        var command = new CreateUserCommand
        {
            Username = "admin",
            Email = "admin@example.com",
            Phone = "+1234567890",
            Password = "P@ssword1",
            Role = UserRole.Admin,
            Status = UserStatus.Active
        };

        var user = mapper.Map<User>(command);

        user.Role.Should().Be(UserRole.Admin);
    }

    // ── User → CreateUserResult ────────────────────────────────────────────────

    [Fact(DisplayName = "Given User When mapping to CreateUserResult Then all fields are mapped")]
    public void Map_User_To_CreateUserResult_MapsAllFields()
    {
        var mapper = CreateMapper();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "johndoe",
            Email = "john@example.com",
            Phone = "+5511777777777",
            Role = UserRole.Manager,
            Status = UserStatus.Active
        };

        var result = mapper.Map<CreateUserResult>(user);

        result.Id.Should().Be(user.Id);
        result.Username.Should().Be("johndoe");
        result.Email.Should().Be("john@example.com");
        result.Phone.Should().Be("+5511777777777");
        result.Role.Should().Be(UserRole.Manager);
        result.Status.Should().Be(UserStatus.Active);
    }

    [Fact(DisplayName = "Given User with Inactive status When mapping to CreateUserResult Then Status is Inactive")]
    public void Map_User_To_CreateUserResult_MapsInactiveStatus()
    {
        var mapper = CreateMapper();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "inactive",
            Email = "i@example.com",
            Phone = "+1234567890",
            Role = UserRole.Customer,
            Status = UserStatus.Inactive
        };

        var result = mapper.Map<CreateUserResult>(user);

        result.Status.Should().Be(UserStatus.Inactive);
    }

    [Fact(DisplayName = "Given User When mapping to CreateUserResult Then Id matches source Id")]
    public void Map_User_To_CreateUserResult_MapsId()
    {
        var mapper = CreateMapper();
        var expectedId = Guid.NewGuid();
        var user = new User
        {
            Id = expectedId,
            Username = "u",
            Email = "u@e.com",
            Phone = "+1234567890",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var result = mapper.Map<CreateUserResult>(user);

        result.Id.Should().Be(expectedId);
    }
}
