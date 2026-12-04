using Shelfwise.Domain.Abstractions;

namespace Shelfwise.Domain.UnitTests.Abstractions;

public sealed class ResultTests
{
    private static readonly Error SomeError = Error.NotFound("Thing.NotFound", "The thing was not found.");

    [Fact]
    public void Success_IsSuccessWithErrorNone()
    {
        var result = Result.Success();

        result.IsSuccess.ShouldBeTrue();
        result.IsFailure.ShouldBeFalse();
        result.Error.ShouldBe(Error.None);
    }

    [Fact]
    public void Failure_CarriesError()
    {
        var result = Result.Failure(SomeError);

        result.IsSuccess.ShouldBeFalse();
        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(SomeError);
    }

    [Fact]
    public void Failure_WithErrorNone_Throws()
    {
        Should.Throw<ArgumentException>(() => Result.Failure(Error.None));
        Should.Throw<ArgumentException>(() => Result.Failure<int>(Error.None));
    }

    [Fact]
    public void Failure_WithNullError_Throws()
    {
        Should.Throw<ArgumentNullException>(() => Result.Failure(null!));
    }

    [Fact]
    public void Value_OnSuccess_ReturnsValue()
    {
        var result = Result.Success(42);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(42);
    }

    [Fact]
    public void Value_OnFailure_Throws()
    {
        var result = Result.Failure<int>(SomeError);

        var exception = Should.Throw<InvalidOperationException>(() => result.Value);
        exception.Message.ShouldContain(SomeError.Code);
    }

    [Fact]
    public void ImplicitConversion_FromValue_IsSuccess()
    {
        Result<string> result = "book";

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe("book");
    }

    [Fact]
    public void ImplicitConversion_FromError_IsFailure()
    {
        Result<string> typed = SomeError;
        Result untyped = SomeError;

        typed.IsFailure.ShouldBeTrue();
        typed.Error.ShouldBe(SomeError);
        untyped.IsFailure.ShouldBeTrue();
        untyped.Error.ShouldBe(SomeError);
    }
}
