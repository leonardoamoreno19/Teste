using Ambev.DeveloperEvaluation.Common.Validation;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Validation;

// Dummy type with no validator registered, used to probe Validator.ValidateAsync
public record ValidatorDummyModel(string Name);

public class ValidatorTests
{
    // ── known implementation limitation ───────────────────────────────────────
    //
    // Validator.ValidateAsync<T> calls Activator.CreateInstance(typeof(IValidator<T>)),
    // which attempts to instantiate an interface directly. This always throws because
    // interfaces cannot be instantiated. The correct approach would be to search
    // loaded assemblies for a concrete IValidator<T> implementation.
    //
    // The tests below document this current behavior.

    [Fact(DisplayName = "Given any model type When calling ValidateAsync Then throws because interface cannot be instantiated")]
    public async Task ValidateAsync_AnyModel_ThrowsDueToInterfaceInstantiation()
    {
        var act = () => Validator.ValidateAsync(new ValidatorDummyModel("test"));

        await act.Should().ThrowAsync<Exception>();
    }

    [Fact(DisplayName = "Given null model When calling ValidateAsync Then throws before null check")]
    public async Task ValidateAsync_NullModel_ThrowsException()
    {
        ValidatorDummyModel? model = null;

        var act = () => Validator.ValidateAsync(model!);

        await act.Should().ThrowAsync<Exception>();
    }
}
