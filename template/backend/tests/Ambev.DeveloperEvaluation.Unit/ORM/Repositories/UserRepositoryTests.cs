using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.ORM.Repositories;

public class UserRepositoryTests
{
    private static DefaultContext CreateContext() =>
        new(new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static User BuildUser(string? email = null) => new()
    {
        Id = Guid.NewGuid(),
        Username = "testuser",
        Email = email ?? $"user{Guid.NewGuid():N}@test.com",
        Password = "hashed_password",
        Phone = "+5511999999999",
        Status = UserStatus.Active,
        Role = UserRole.Customer
    };

    [Fact(DisplayName = "Given valid user When creating Then persists and returns user with correct ID")]
    public async Task CreateAsync_ValidUser_ReturnsUserWithId()
    {
        await using var context = CreateContext();
        var repo = new UserRepository(context);
        var user = BuildUser();

        var result = await repo.CreateAsync(user);

        result.Id.Should().Be(user.Id);
        context.Users.Count().Should().Be(1);
    }

    [Fact(DisplayName = "Given created user When getting by ID Then returns same user")]
    public async Task GetByIdAsync_ExistingUser_ReturnsUser()
    {
        await using var context = CreateContext();
        var repo = new UserRepository(context);
        var user = BuildUser();
        await repo.CreateAsync(user);

        var result = await repo.GetByIdAsync(user.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
        result.Username.Should().Be(user.Username);
        result.Email.Should().Be(user.Email);
    }

    [Fact(DisplayName = "Given unknown ID When getting by ID Then returns null")]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        await using var context = CreateContext();
        var repo = new UserRepository(context);

        var result = await repo.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given created user When getting by email Then returns user")]
    public async Task GetByEmailAsync_ExistingEmail_ReturnsUser()
    {
        await using var context = CreateContext();
        var repo = new UserRepository(context);
        var user = BuildUser("match@test.com");
        await repo.CreateAsync(user);

        var result = await repo.GetByEmailAsync("match@test.com");

        result.Should().NotBeNull();
        result!.Email.Should().Be("match@test.com");
    }

    [Fact(DisplayName = "Given unknown email When getting by email Then returns null")]
    public async Task GetByEmailAsync_UnknownEmail_ReturnsNull()
    {
        await using var context = CreateContext();
        var repo = new UserRepository(context);

        var result = await repo.GetByEmailAsync("nobody@test.com");

        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given multiple users When searching by email Then returns only correct user")]
    public async Task GetByEmailAsync_MultipleUsers_ReturnsCorrectOne()
    {
        await using var context = CreateContext();
        var repo = new UserRepository(context);
        await repo.CreateAsync(BuildUser("alpha@test.com"));
        await repo.CreateAsync(BuildUser("beta@test.com"));

        var result = await repo.GetByEmailAsync("beta@test.com");

        result.Should().NotBeNull();
        result!.Email.Should().Be("beta@test.com");
    }

    [Fact(DisplayName = "Given existing user When deleting Then returns true and removes from db")]
    public async Task DeleteAsync_ExistingUser_ReturnsTrueAndRemoves()
    {
        await using var context = CreateContext();
        var repo = new UserRepository(context);
        var user = BuildUser();
        await repo.CreateAsync(user);

        var result = await repo.DeleteAsync(user.Id);

        result.Should().BeTrue();
        context.Users.Count().Should().Be(0);
    }

    [Fact(DisplayName = "Given unknown ID When deleting Then returns false")]
    public async Task DeleteAsync_UnknownId_ReturnsFalse()
    {
        await using var context = CreateContext();
        var repo = new UserRepository(context);

        var result = await repo.DeleteAsync(Guid.NewGuid());

        result.Should().BeFalse();
    }

    [Fact(DisplayName = "Given deleted user When getting by ID Then returns null")]
    public async Task GetByIdAsync_AfterDelete_ReturnsNull()
    {
        await using var context = CreateContext();
        var repo = new UserRepository(context);
        var user = BuildUser();
        await repo.CreateAsync(user);
        await repo.DeleteAsync(user.Id);

        var result = await repo.GetByIdAsync(user.Id);

        result.Should().BeNull();
    }
}
