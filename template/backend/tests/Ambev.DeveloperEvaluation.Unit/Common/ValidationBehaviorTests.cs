using Ambev.DeveloperEvaluation.Common.Validation;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common;

// Public top-level stubs required so NSubstitute can proxy IValidator<T>
// against the strong-named FluentValidation assembly.
public record ValidationTestRequest : IRequest<ValidationTestResponse>;
public record ValidationTestResponse(string Value = "ok");

public class ValidationBehaviorTests
{
    private static RequestHandlerDelegate<ValidationTestResponse> NextReturning(ValidationTestResponse response)
    {
        var next = Substitute.For<RequestHandlerDelegate<ValidationTestResponse>>();
        next().Returns(Task.FromResult(response));
        return next;
    }

    private static IValidator<ValidationTestRequest> PassingValidator()
    {
        var v = Substitute.For<IValidator<ValidationTestRequest>>();
        v.ValidateAsync(
                Arg.Any<ValidationContext<ValidationTestRequest>>(),
                Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        return v;
    }

    private static IValidator<ValidationTestRequest> FailingValidator(params string[] messages)
    {
        var failures = messages.Select(m => new ValidationFailure("Field", m)).ToList();
        var v = Substitute.For<IValidator<ValidationTestRequest>>();
        v.ValidateAsync(
                Arg.Any<ValidationContext<ValidationTestRequest>>(),
                Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(failures));
        return v;
    }

    // ── no validators ──────────────────────────────────────────────────────────

    [Fact(DisplayName = "Given no validators When handling Then calls next and returns response")]
    public async Task Handle_NoValidators_CallsNextAndReturnsResponse()
    {
        // Given
        var behavior = new ValidationBehavior<ValidationTestRequest, ValidationTestResponse>([]);
        var expected = new ValidationTestResponse("result");
        var next = NextReturning(expected);

        // When
        var result = await behavior.Handle(new ValidationTestRequest(), next, CancellationToken.None);

        // Then
        result.Should().Be(expected);
        await next.Received(1)();
    }

    // ── single passing validator ───────────────────────────────────────────────

    [Fact(DisplayName = "Given single passing validator When handling Then calls next and returns response")]
    public async Task Handle_SinglePassingValidator_CallsNext()
    {
        // Given
        var behavior = new ValidationBehavior<ValidationTestRequest, ValidationTestResponse>(
            [PassingValidator()]);
        var expected = new ValidationTestResponse("result");
        var next = NextReturning(expected);

        // When
        var result = await behavior.Handle(new ValidationTestRequest(), next, CancellationToken.None);

        // Then
        result.Should().Be(expected);
        await next.Received(1)();
    }

    // ── single failing validator ───────────────────────────────────────────────

    [Fact(DisplayName = "Given single failing validator When handling Then throws ValidationException")]
    public async Task Handle_SingleFailingValidator_ThrowsValidationException()
    {
        // Given
        var behavior = new ValidationBehavior<ValidationTestRequest, ValidationTestResponse>(
            [FailingValidator("Field is required")]);
        var next = NextReturning(new ValidationTestResponse());

        // When
        var act = () => behavior.Handle(new ValidationTestRequest(), next, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Field is required*");
    }

    [Fact(DisplayName = "Given single failing validator When handling Then next is never called")]
    public async Task Handle_SingleFailingValidator_NextIsNotCalled()
    {
        // Given
        var behavior = new ValidationBehavior<ValidationTestRequest, ValidationTestResponse>(
            [FailingValidator("Error")]);
        var next = NextReturning(new ValidationTestResponse());

        // When
        try { await behavior.Handle(new ValidationTestRequest(), next, CancellationToken.None); }
        catch (ValidationException) { }

        // Then
        await next.DidNotReceive()();
    }

    // ── multiple validators, all passing ──────────────────────────────────────

    [Fact(DisplayName = "Given multiple passing validators When handling Then calls next once")]
    public async Task Handle_MultiplePassingValidators_CallsNextOnce()
    {
        // Given
        var behavior = new ValidationBehavior<ValidationTestRequest, ValidationTestResponse>(
            [PassingValidator(), PassingValidator(), PassingValidator()]);
        var next = NextReturning(new ValidationTestResponse("ok"));

        // When
        var result = await behavior.Handle(new ValidationTestRequest(), next, CancellationToken.None);

        // Then
        result.Value.Should().Be("ok");
        await next.Received(1)();
    }

    // ── multiple validators, one fails ────────────────────────────────────────

    [Fact(DisplayName = "Given one failing validator among several When handling Then throws and next is not called")]
    public async Task Handle_OneFailingAmongMany_ThrowsAndNextNotCalled()
    {
        // Given
        var behavior = new ValidationBehavior<ValidationTestRequest, ValidationTestResponse>(
            [PassingValidator(), FailingValidator("Bad value"), PassingValidator()]);
        var next = NextReturning(new ValidationTestResponse());

        // When
        var act = () => behavior.Handle(new ValidationTestRequest(), next, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<ValidationException>();
        await next.DidNotReceive()();
    }

    // ── multiple validators, all fail ─────────────────────────────────────────

    [Fact(DisplayName = "Given multiple failing validators When handling Then exception contains all failures")]
    public async Task Handle_MultipleFailingValidators_ExceptionContainsAllFailures()
    {
        // Given
        var behavior = new ValidationBehavior<ValidationTestRequest, ValidationTestResponse>(
            [FailingValidator("Error A"), FailingValidator("Error B", "Error C")]);
        var next = NextReturning(new ValidationTestResponse());

        // When
        var act = async () => await behavior.Handle(new ValidationTestRequest(), next, CancellationToken.None);

        // Then
        var ex = await act.Should().ThrowAsync<ValidationException>();
        ex.Which.Errors.Should().HaveCount(3);
        ex.Which.Errors.Select(e => e.ErrorMessage)
            .Should().Contain(new[] { "Error A", "Error B", "Error C" });
    }

    // ── cancellation token is forwarded ──────────────────────────────────────

    [Fact(DisplayName = "Given cancellation token When handling Then token is passed to all validators")]
    public async Task Handle_WithCancellationToken_TokenForwardedToValidators()
    {
        // Given
        var cts = new CancellationTokenSource();
        var validator = PassingValidator();
        var behavior = new ValidationBehavior<ValidationTestRequest, ValidationTestResponse>([validator]);
        var next = NextReturning(new ValidationTestResponse());

        // When
        await behavior.Handle(new ValidationTestRequest(), next, cts.Token);

        // Then
        await validator.Received(1).ValidateAsync(
            Arg.Any<ValidationContext<ValidationTestRequest>>(),
            cts.Token);
    }

    // ── all validators are invoked ────────────────────────────────────────────

    [Fact(DisplayName = "Given multiple validators When handling Then all validators are called")]
    public async Task Handle_MultipleValidators_AllAreInvoked()
    {
        // Given
        var v1 = PassingValidator();
        var v2 = PassingValidator();
        var behavior = new ValidationBehavior<ValidationTestRequest, ValidationTestResponse>([v1, v2]);
        var next = NextReturning(new ValidationTestResponse());

        // When
        await behavior.Handle(new ValidationTestRequest(), next, CancellationToken.None);

        // Then
        await v1.Received(1).ValidateAsync(
            Arg.Any<ValidationContext<ValidationTestRequest>>(),
            Arg.Any<CancellationToken>());
        await v2.Received(1).ValidateAsync(
            Arg.Any<ValidationContext<ValidationTestRequest>>(),
            Arg.Any<CancellationToken>());
    }
}
