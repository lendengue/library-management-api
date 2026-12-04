using System.Diagnostics.CodeAnalysis;

namespace Shelfwise.Domain.Abstractions;

/// <summary>
/// An expected failure, returned inside a <see cref="Result"/> instead of thrown.
/// </summary>
/// <param name="Code">Stable, machine-readable code (e.g. <c>Loan.MemberHasOverdueLoans</c>).</param>
/// <param name="Message">Human-readable description.</param>
/// <param name="Type">Category, used to choose the HTTP status code.</param>
[SuppressMessage(
    "Naming",
    "CA1716:Identifiers should not match keywords",
    Justification = "'Error' is only reserved in Visual Basic; the name comes from the domain specification.")]
public sealed record Error(string Code, string Message, ErrorType Type)
{
    /// <summary>The absence of an error, carried by successful results.</summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);

    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);

    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);

    public static Error Forbidden(string code, string message) => new(code, message, ErrorType.Forbidden);

    public static Error BusinessRule(string code, string message) => new(code, message, ErrorType.BusinessRule);
}
