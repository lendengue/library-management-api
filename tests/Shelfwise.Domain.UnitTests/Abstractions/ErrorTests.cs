using Shelfwise.Domain.Abstractions;

namespace Shelfwise.Domain.UnitTests.Abstractions;

public sealed class ErrorTests
{
    [Fact]
    public void Errors_WithSameValues_AreEqual()
    {
        Error.Conflict("Code", "Message").ShouldBe(new Error("Code", "Message", ErrorType.Conflict));
    }

    [Fact]
    public void Factories_SetTheMatchingType()
    {
        Error.Validation("c", "m").Type.ShouldBe(ErrorType.Validation);
        Error.NotFound("c", "m").Type.ShouldBe(ErrorType.NotFound);
        Error.Conflict("c", "m").Type.ShouldBe(ErrorType.Conflict);
        Error.Forbidden("c", "m").Type.ShouldBe(ErrorType.Forbidden);
        Error.BusinessRule("c", "m").Type.ShouldBe(ErrorType.BusinessRule);
    }

    [Fact]
    public void None_HasNoCodeAndNoneType()
    {
        Error.None.Code.ShouldBeEmpty();
        Error.None.Type.ShouldBe(ErrorType.None);
    }
}
