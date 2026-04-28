using Ambev.DeveloperEvaluation.Common.Validation;
using FluentAssertions;
using FluentValidation.Results;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Validation;

public class ValidationErrorDetailTests
{
    // ── default construction ──────────────────────────────────────────────────

    [Fact(DisplayName = "Given default instance When reading properties Then Error and Detail are empty strings")]
    public void DefaultInstance_ErrorAndDetailAreEmpty()
    {
        var detail = new ValidationErrorDetail();

        detail.Error.Should().BeEmpty();
        detail.Detail.Should().BeEmpty();
    }

    // ── explicit cast operator ────────────────────────────────────────────────

    [Fact(DisplayName = "Given ValidationFailure When casting Then Error maps from ErrorCode")]
    public void ExplicitCast_FromValidationFailure_MapsErrorCodeToError()
    {
        var failure = new ValidationFailure("Field", "Field is required")
        {
            ErrorCode = "NotEmptyValidator"
        };

        var detail = (ValidationErrorDetail)failure;

        detail.Error.Should().Be("NotEmptyValidator");
    }

    [Fact(DisplayName = "Given ValidationFailure When casting Then Detail maps from ErrorMessage")]
    public void ExplicitCast_FromValidationFailure_MapsErrorMessageToDetail()
    {
        var failure = new ValidationFailure("Email", "Email must be valid");

        var detail = (ValidationErrorDetail)failure;

        detail.Detail.Should().Be("Email must be valid");
    }

    [Fact(DisplayName = "Given ValidationFailure with empty ErrorCode When casting Then Error is empty string")]
    public void ExplicitCast_EmptyErrorCode_MapsEmptyStringToError()
    {
        var failure = new ValidationFailure("Field", "Some message")
        {
            ErrorCode = string.Empty
        };

        var detail = (ValidationErrorDetail)failure;

        detail.Error.Should().BeEmpty();
    }

    [Fact(DisplayName = "Given ValidationFailure When casting Then produces independent instance each time")]
    public void ExplicitCast_CalledTwice_ProducesIndependentInstances()
    {
        var failure = new ValidationFailure("Field", "Error") { ErrorCode = "Code" };

        var detail1 = (ValidationErrorDetail)failure;
        var detail2 = (ValidationErrorDetail)failure;

        detail1.Should().NotBeSameAs(detail2);
        detail1.Error.Should().Be(detail2.Error);
        detail1.Detail.Should().Be(detail2.Detail);
    }
}
