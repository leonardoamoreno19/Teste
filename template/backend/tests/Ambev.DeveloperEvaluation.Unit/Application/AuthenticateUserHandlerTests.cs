using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class AuthenticateUserHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly AuthenticateUserHandler _handler;

    public AuthenticateUserHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
        _handler = new AuthenticateUserHandler(_userRepository, _passwordHasher, _jwtTokenGenerator);
    }

    [Fact(DisplayName = "Given valid credentials When authenticating Then returns token and user info")]
    public async Task Handle_ValidCredentials_ReturnsAuthResult()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        user.Status = UserStatus.Active;
        var command = new AuthenticateUserCommand { Email = user.Email, Password = "plain" };
        const string expectedToken = "jwt.token.here";

        _userRepository.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.VerifyPassword("plain", user.Password).Returns(true);
        _jwtTokenGenerator.GenerateToken(user).Returns(expectedToken);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Token.Should().Be(expectedToken);
        result.Email.Should().Be(user.Email);
        _jwtTokenGenerator.Received(1).GenerateToken(user);
    }

    [Fact(DisplayName = "Given unknown email When authenticating Then throws UnauthorizedAccessException")]
    public async Task Handle_UserNotFound_ThrowsUnauthorizedAccessException()
    {
        // Given
        var command = new AuthenticateUserCommand { Email = "ghost@example.com", Password = "any" };

        _userRepository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).ReturnsNull();

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid credentials");
    }

    [Fact(DisplayName = "Given wrong password When authenticating Then throws UnauthorizedAccessException")]
    public async Task Handle_WrongPassword_ThrowsUnauthorizedAccessException()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        user.Status = UserStatus.Active;
        var command = new AuthenticateUserCommand { Email = user.Email, Password = "wrong" };

        _userRepository.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.VerifyPassword("wrong", user.Password).Returns(false);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid credentials");
    }

    [Fact(DisplayName = "Given inactive user When authenticating Then throws UnauthorizedAccessException")]
    public async Task Handle_InactiveUser_ThrowsUnauthorizedAccessException()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        user.Status = UserStatus.Inactive;
        var command = new AuthenticateUserCommand { Email = user.Email, Password = "plain" };

        _userRepository.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.VerifyPassword("plain", user.Password).Returns(true);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*not active*");
    }

    [Fact(DisplayName = "Given suspended user When authenticating Then throws UnauthorizedAccessException")]
    public async Task Handle_SuspendedUser_ThrowsUnauthorizedAccessException()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        user.Status = UserStatus.Suspended;
        var command = new AuthenticateUserCommand { Email = user.Email, Password = "plain" };

        _userRepository.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.VerifyPassword("plain", user.Password).Returns(true);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*not active*");
    }

    [Fact(DisplayName = "Given valid credentials When authenticating Then JWT generator is called once")]
    public async Task Handle_ValidCredentials_CallsJwtGeneratorOnce()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        user.Status = UserStatus.Active;
        var command = new AuthenticateUserCommand { Email = user.Email, Password = "plain" };

        _userRepository.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.VerifyPassword("plain", user.Password).Returns(true);
        _jwtTokenGenerator.GenerateToken(user).Returns("token");

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        _jwtTokenGenerator.Received(1).GenerateToken(user);
    }
}
