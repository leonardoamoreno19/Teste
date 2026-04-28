using Ambev.DeveloperEvaluation.Common.Security;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Security;

public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher _hasher = new();

    // ── HashPassword ──────────────────────────────────────────────────────────

    [Fact(DisplayName = "Given plain text password When hashing Then returns non-empty string")]
    public void HashPassword_PlainText_ReturnsNonEmptyString()
    {
        var hash = _hasher.HashPassword("MySecretPass1!");

        hash.Should().NotBeNullOrEmpty();
    }

    [Fact(DisplayName = "Given plain text password When hashing Then result starts with BCrypt prefix")]
    public void HashPassword_PlainText_ReturnsBCryptFormattedHash()
    {
        var hash = _hasher.HashPassword("MySecretPass1!");

        hash.Should().StartWith("$2");
    }

    [Fact(DisplayName = "Given same password When hashing twice Then produces different hashes (salted)")]
    public void HashPassword_SamePasswordTwice_ProducesDifferentHashes()
    {
        var hash1 = _hasher.HashPassword("MySecretPass1!");
        var hash2 = _hasher.HashPassword("MySecretPass1!");

        hash1.Should().NotBe(hash2);
    }

    // ── VerifyPassword ────────────────────────────────────────────────────────

    [Fact(DisplayName = "Given correct password and its hash When verifying Then returns true")]
    public void VerifyPassword_CorrectPassword_ReturnsTrue()
    {
        const string password = "MySecretPass1!";
        var hash = _hasher.HashPassword(password);

        var result = _hasher.VerifyPassword(password, hash);

        result.Should().BeTrue();
    }

    [Fact(DisplayName = "Given wrong password and a hash When verifying Then returns false")]
    public void VerifyPassword_WrongPassword_ReturnsFalse()
    {
        var hash = _hasher.HashPassword("CorrectPassword1!");

        var result = _hasher.VerifyPassword("WrongPassword1!", hash);

        result.Should().BeFalse();
    }

    [Fact(DisplayName = "Given password with different casing When verifying Then returns false (case-sensitive)")]
    public void VerifyPassword_DifferentCase_ReturnsFalse()
    {
        var hash = _hasher.HashPassword("password");

        var result = _hasher.VerifyPassword("PASSWORD", hash);

        result.Should().BeFalse();
    }

    [Fact(DisplayName = "Given empty password When hashing and verifying Then round-trips correctly")]
    public void VerifyPassword_EmptyPassword_RoundTripsCorrectly()
    {
        var hash = _hasher.HashPassword(string.Empty);

        var result = _hasher.VerifyPassword(string.Empty, hash);

        result.Should().BeTrue();
    }

    [Fact(DisplayName = "Given hash produced by different password When verifying correct password Then returns false")]
    public void VerifyPassword_HashFromDifferentPassword_ReturnsFalse()
    {
        var hash = _hasher.HashPassword("FirstPassword1!");

        var result = _hasher.VerifyPassword("SecondPassword1!", hash);

        result.Should().BeFalse();
    }
}
