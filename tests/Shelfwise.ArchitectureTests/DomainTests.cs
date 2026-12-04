using Shelfwise.Domain.Abstractions;

namespace Shelfwise.ArchitectureTests;

public sealed class DomainTests
{
    /// <summary>
    /// Domain event names that may skip the past-tense rule. Keep it empty unless a decision says otherwise.
    /// </summary>
    private static readonly HashSet<string> EventNameExceptions = [];

    [Fact]
    public void Entities_HaveNoPublicSetters()
    {
        var entities = TypeInspection.TypesIn(Assemblies.Domain)
            .Where(t => TypeInspection.DerivesFromGeneric(t, typeof(Entity<>)))
            .ToList();

        entities.ShouldNotBeEmpty();
        var violations = entities
            .SelectMany(t => TypeInspection.PublicSetters(t, allowInit: false).Concat(TypeInspection.PublicMutableFields(t)))
            .ToList();

        violations.ShouldBeEmpty();
    }

    [Fact]
    public void ValueObjects_AreImmutable()
    {
        // Value objects are records (ADR 0001); positional `init` properties are allowed, `set` is not.
        var records = TypeInspection.TypesIn(Assemblies.Domain)
            .Where(TypeInspection.IsRecord)
            .ToList();

        records.ShouldNotBeEmpty();
        var violations = records
            .SelectMany(t => TypeInspection.PublicSetters(t, allowInit: true).Concat(TypeInspection.PublicMutableFields(t)))
            .ToList();

        violations.ShouldBeEmpty();
    }

    [Fact]
    public void ValueObjectClasses_AreSealed()
    {
        var unsealed = TypeInspection.TypesIn(Assemblies.Domain)
            .Where(t => TypeInspection.IsRecord(t) && t.IsClass && !t.IsAbstract && !t.IsSealed)
            .Select(t => t.FullName)
            .ToList();

        unsealed.ShouldBeEmpty();
    }

    [Fact(Skip = "No domain events yet: enabled in F1 phase 8 (F1_DOMINIO 8.4).")]
    public void DomainEvents_AreNamedInThePastTense()
    {
        var events = TypeInspection.TypesIn(Assemblies.Domain)
            .Where(t => typeof(IDomainEvent).IsAssignableFrom(t) && t is { IsInterface: false, IsAbstract: false })
            .ToList();

        events.ShouldNotBeEmpty();
        var violations = events
            .Where(t => !t.Name.EndsWith("ed", StringComparison.Ordinal) && !EventNameExceptions.Contains(t.Name))
            .Select(t => t.FullName)
            .ToList();

        violations.ShouldBeEmpty();
    }
}
