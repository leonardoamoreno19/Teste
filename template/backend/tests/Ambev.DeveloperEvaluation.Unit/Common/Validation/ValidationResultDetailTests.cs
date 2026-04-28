using Ambev.DeveloperEvaluation.Common.Validation;
using FluentAssertions;
using FluentValidation.Results;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Validation;

public class ValidationResultDetailTests
{
    // ── default constructor ───────────────────────────────────────────────────

    [Fact(DisplayName = "Given default constructor When reading properties Then IsValid is false and Errors is empty")]
    public void DefaultConstructor_IsValidFalse_ErrorsEmpty()
    {
        var result = new ValidationResultDetail();

        result.IsValid.Should().BeFalse();
        result.Errors.Should().BeEmpty();
    }

    [Fact(DisplayName = "Given default constructor When setting IsValid Then property reflects new value")]
    public void DefaultConstructor_SetIsValid_PropertyUpdates()
    {
        var result = new ValidationResultDetail { IsValid = true };

        result.IsValid.Should().BeTrue();
    }

    // ── constructor from ValidationResult ─────────────────────────────────────

    [Fact(DisplayName = "Given valid ValidationResult When constructing Then IsValid is true")]
    public void FromValidationResult_ValidResult_IsValidTrue()
    {
        var validationResult = new ValidationResult();

        var detail = new ValidationResultDetail(validationResult);

        detail.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Given valid ValidationResult When constructing Then Errors collection is empty")]
    public void FromValidationResult_ValidResult_ErrorsEmpty()
    {
        var validationResult = new ValidationResult();

        var detail = new ValidationResultDetail(validationResult);

        detail.Errors.Should().BeEmpty();
    }

    [Fact(DisplayName = "Given invalid ValidationResult When constructing Then IsValid is false")]
    public void FromValidationResult_InvalidResult_IsValidFalse()
    {
        var failures = new List<ValidationFailure>
        {
            new("Field", "Field is required") { ErrorCode = "NotEmpty" }
        };
        var validationResult = new ValidationResult(failures);

        var detail = new ValidationResultDetail(validationResult);

        detail.IsValid.Should().BeFalse();
    }

    [Fact(DisplayName = "Given invalid ValidationResult with one error When constructing Then Errors contains one item")]
    public void FromValidationResult_SingleError_ErrorsMappedCorrectly()
    {
        var failures = new List<ValidationFailure>
        {
            new("Email", "Email is invalid") { ErrorCode = "EmailValidator" }
        };
        var validationResult = new ValidationResult(failures);

        var detail = new ValidationResultDetail(validationResult);

        detail.Errors.Should().HaveCount(1);
        detail.Errors.First().Detail.Should().Be("Email is invalid");
        detail.Errors.First().Error.Should().Be("EmailValidator");
    }

    [Fact(DisplayName = "Given invalid ValidationResult with multiple errors When constructing Then all errors are mapped")]
    public void FromValidationResult_MultipleErrors_AllErrorsMapped()
    {
        var failures = new List<ValidationFailure>
        {
            new("Name", "Name is required") { ErrorCode = "NotEmpty" },
            new("Email", "Email is invalid") { ErrorCode = "EmailValidator" },
            new("Phone", "Phone is too short") { ErrorCode = "MinLength" }
        };
        var validationResult = new ValidationResult(failures);

        var detail = new ValidationResultDetail(validationResult);

        detail.Errors.Should().HaveCount(3);
        detail.Errors.Select(e => e.Detail)
            .Should().Contain(new[] { "Name is required", "Email is invalid", "Phone is too short" });
    }
}
