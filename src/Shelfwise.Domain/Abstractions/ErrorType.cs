namespace Shelfwise.Domain.Abstractions;

/// <summary>
/// Category of an <see cref="Error"/>. The API maps each one to an HTTP status code.
/// </summary>
public enum ErrorType
{
    /// <summary>No error. Only used by <see cref="Error.None"/>.</summary>
    None = 0,
    Validation,
    NotFound,
    Conflict,
    Forbidden,
    BusinessRule,
}
