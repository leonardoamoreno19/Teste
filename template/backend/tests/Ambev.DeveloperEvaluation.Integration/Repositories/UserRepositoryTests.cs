using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Integration.Common;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Repositories;

public class UserRepositoryTests
{
    private static User BuildUser(string? email = null) => new()
    {
        Id = Guid.NewGuid(),
        Username = "testuser",
        Email = email ?? $"user{Guid.NewGuid():N}@test.com",
        Password = "hashed",
        Phone = "+5511999999999",
        Status = UserStatus.Active,
        Role = UserRole.Customer
    };

    [Fact(DisplayName = "Given valid user When creating Then persists and returns user")]
    public async Task CreateAsync_ValidUser_PersistsUser()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new UserRepository(context);
        var user = BuildUser();

        // When
        var result = await repo.CreateAsync(user);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
        context.Users.Count().Should().Be(1);
    }

    [Fact(DisplayName = "Given existing user ID When getting by ID Then returns user")]
    public async Task GetByIdAsync_ExistingId_ReturnsUser()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new UserRepository(context);
        var user = BuildUser();
        await repo.CreateAsync(user);

        // When
        var result = await repo.GetByIdAsync(user.Id);

        // Then
        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
        result.Email.Should().Be(user.Email);
    }

    [Fact(DisplayName = "Given non-existent ID When getting by ID Then returns null")]
    public async Task GetByIdAsync_NonExistentId_ReturnsNull()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new UserRepository(context);

        // When
        var result = await repo.GetByIdAsync(Guid.NewGuid());

        // Then
        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given existing email When getting by email Then returns user")]
    public async Task GetByEmailAsync_ExistingEmail_ReturnsUser()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new UserRepository(context);
        var user = BuildUser("find@test.com");
        await repo.CreateAsync(user);

        // When
        var result = await repo.GetByEmailAsync("find@test.com");

        // Then
        result.Should().NotBeNull();
        result!.Email.Should().Be("find@test.com");
    }

    [Fact(DisplayName = "Given non-existent email When getting by email Then returns null")]
    public async Task GetByEmailAsync_NonExistentEmail_ReturnsNull()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new UserRepository(context);

        // When
        var result = await repo.GetByEmailAsync("ghost@test.com");

        // Then
        result.Should().BeNull();
    }

    [Fact(DisplayName = "Given existing user When deleting Then removes from database")]
    public async Task DeleteAsync_ExistingUser_RemovesUser()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new UserRepository(context);
        var user = BuildUser();
        await repo.CreateAsync(user);

        // When
        var result = await repo.DeleteAsync(user.Id);

        // Then
        result.Should().BeTrue();
        context.Users.Count().Should().Be(0);
    }

    [Fact(DisplayName = "Given non-existent user When deleting Then returns false")]
    public async Task DeleteAsync_NonExistentUser_ReturnsFalse()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new UserRepository(context);

        // When
        var result = await repo.DeleteAsync(Guid.NewGuid());

        // Then
        result.Should().BeFalse();
    }

    [Fact(DisplayName = "Given two users with different emails When searching Then returns correct user")]
    public async Task GetByEmailAsync_MultipleUsers_ReturnsCorrectOne()
    {
        // Given
        await using var context = TestDbContextFactory.Create();
        var repo = new UserRepository(context);
        await repo.CreateAsync(BuildUser("a@test.com"));
        await repo.CreateAsync(BuildUser("b@test.com"));

        // When
        var result = await repo.GetByEmailAsync("b@test.com");

        // Then
        result.Should().NotBeNull();
        result!.Email.Should().Be("b@test.com");
    }
}
