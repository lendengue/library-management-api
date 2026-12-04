namespace Shelfwise.ArchitectureTests;

public sealed class ApplicationTests
{
    // The handler interfaces arrive in F2; until then they are matched by name.
    private static readonly HashSet<string> HandlerInterfaces =
        ["ICommandHandler`2", "IQueryHandler`2", "IDomainEventHandler`1"];

    [Fact(Skip = "No handlers yet: enabled in F2 phase 1 (F2_APLICACAO 1.4).")]
    public void Handlers_AreSealedAndInternal()
    {
        // Query handlers live in Infrastructure (F2 D8), so both assemblies are scanned.
        var handlers = TypeInspection.TypesIn(Assemblies.Application)
            .Concat(TypeInspection.TypesIn(Assemblies.Infrastructure))
            .Where(t => t is { IsClass: true, IsAbstract: false } && t.GetInterfaces().Any(IsHandlerInterface))
            .ToList();

        handlers.ShouldNotBeEmpty();
        var violations = handlers
            .Where(t => !t.IsSealed || t.IsVisible)
            .Select(t => t.FullName)
            .ToList();

        violations.ShouldBeEmpty();
    }

    private static bool IsHandlerInterface(Type type) =>
        type.IsGenericType && HandlerInterfaces.Contains(type.GetGenericTypeDefinition().Name);
}
