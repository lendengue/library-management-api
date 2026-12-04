namespace Shelfwise.Domain.Abstractions;

/// <summary>
/// Something that happened in the domain. Names are in the past tense (e.g. <c>LoanCreated</c>).
/// </summary>
public interface IDomainEvent
{
    /// <summary>When the event happened.</summary>
    DateTimeOffset OccurredAt { get; }
}
