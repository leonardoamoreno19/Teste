using Ambev.DeveloperEvaluation.Common.Security;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using System.IdentityModel.Tokens.Jwt;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Security;

public class JwtTokenGeneratorTests
{
    // 32-byte minimum for HMAC-SHA256
    private const string SecretKey = "super-secret-key-for-unit-tests-minimum-256bits!";

    private static JwtTokenGenerator CreateGenerator()
    {
        var config = Substitute.For<IConfiguration>();
        config["Jwt:SecretKey"].Returns(SecretKey);
        return new JwtTokenGenerator(config);
    }

    private static IUser BuildUser(string id = "user-id-123", string username = "johndoe", string role = "Admin")
    {
        var user = Substitute.For<IUser>();
        user.Id.Returns(id);
        user.Username.Returns(username);
        user.Role.Returns(role);
        return user;
    }

    // ── token format ──────────────────────────────────────────────────────────

    [Fact(DisplayName = "Given valid user When generating token Then returns non-empty string")]
    public void GenerateToken_ValidUser_ReturnsNonEmptyString()
    {
        var generator = CreateGenerator();
        var user = BuildUser();

        var token = generator.GenerateToken(user);

        token.Should().NotBeNullOrEmpty();
    }

    [Fact(DisplayName = "Given valid user When generating token Then token has three JWT segments")]
    public void GenerateToken_ValidUser_HasThreeSegments()
    {
        var generator = CreateGenerator();
        var user = BuildUser();

        var token = generator.GenerateToken(user);

        token.Split('.').Should().HaveCount(3);
    }

    // ── claims ────────────────────────────────────────────────────────────────

    [Fact(DisplayName = "Given user with ID When generating token Then token contains user ID as claim")]
    public void GenerateToken_ValidUser_ContainsUserIdClaim()
    {
        var generator = CreateGenerator();
        var user = BuildUser(id: "abc-123");

        var token = generator.GenerateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwt.Claims.Should().Contain(c => c.Value == "abc-123");
    }

    [Fact(DisplayName = "Given user with username When generating token Then token contains username as claim")]
    public void GenerateToken_ValidUser_ContainsUsernameClaim()
    {
        var generator = CreateGenerator();
        var user = BuildUser(username: "janedoe");

        var token = generator.GenerateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwt.Claims.Should().Contain(c => c.Value == "janedoe");
    }

    [Fact(DisplayName = "Given user with role When generating token Then token contains role as claim")]
    public void GenerateToken_ValidUser_ContainsRoleClaim()
    {
        var generator = CreateGenerator();
        var user = BuildUser(role: "Manager");

        var token = generator.GenerateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwt.Claims.Should().Contain(c => c.Value == "Manager");
    }

    // ── expiry ────────────────────────────────────────────────────────────────

    [Fact(DisplayName = "Given valid user When generating token Then token expires in eight hours")]
    public void GenerateToken_ValidUser_ExpiresInEightHours()
    {
        var generator = CreateGenerator();
        var user = BuildUser();
        var before = DateTime.UtcNow;

        var token = generator.GenerateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwt.ValidTo.Should().BeCloseTo(before.AddHours(8), TimeSpan.FromSeconds(30));
    }

    // ── algorithm ─────────────────────────────────────────────────────────────

    [Fact(DisplayName = "Given valid user When generating token Then algorithm is HmacSha256")]
    public void GenerateToken_ValidUser_UsesHmacSha256Algorithm()
    {
        var generator = CreateGenerator();
        var user = BuildUser();

        var token = generator.GenerateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwt.Header.Alg.Should().Be("HS256");
    }

    // ── different users produce different tokens ───────────────────────────────

    [Fact(DisplayName = "Given two different users When generating tokens Then tokens are different")]
    public void GenerateToken_DifferentUsers_ProduceDifferentTokens()
    {
        var generator = CreateGenerator();
        var userA = BuildUser(id: "id-A", username: "alice");
        var userB = BuildUser(id: "id-B", username: "bob");

        var tokenA = generator.GenerateToken(userA);
        var tokenB = generator.GenerateToken(userB);

        tokenA.Should().NotBe(tokenB);
    }
}
