using NetArchTest.Rules;

namespace Shelfwise.ArchitectureTests;

public sealed class LayerTests
{
    private const string EntityFrameworkCore = "Microsoft.EntityFrameworkCore";
    private const string AspNetCore = "Microsoft.AspNetCore";

    [Fact]
    public void Domain_DoesNotDependOnOtherLayersOrFrameworks()
    {
        var result = Types.InAssembly(Assemblies.Domain)
            .ShouldNot()
            .HaveDependencyOnAny(
                Assemblies.ApplicationNamespace,
                Assemblies.InfrastructureNamespace,
                Assemblies.ApiNamespace,
                EntityFrameworkCore,
                AspNetCore)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(TypeInspection.Describe(result));
    }

    [Fact]
    public void Application_DoesNotDependOnInfrastructureApiOrEfCore()
    {
        var result = Types.InAssembly(Assemblies.Application)
            .ShouldNot()
            .HaveDependencyOnAny(
                Assemblies.InfrastructureNamespace,
                Assemblies.ApiNamespace,
                EntityFrameworkCore)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(TypeInspection.Describe(result));
    }

    [Fact]
    public void Infrastructure_DoesNotDependOnApi()
    {
        var result = Types.InAssembly(Assemblies.Infrastructure)
            .ShouldNot()
            .HaveDependencyOn(Assemblies.ApiNamespace)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(TypeInspection.Describe(result));
    }

    [Fact]
    public void ProjectReferences_FollowTheDependencyRule()
    {
        static string[] ReferencedShelfwise(System.Reflection.Assembly assembly) =>
            [.. assembly.GetReferencedAssemblies()
                .Select(a => a.Name!)
                .Where(n => n.StartsWith("Shelfwise.", StringComparison.Ordinal))
                .Order(StringComparer.Ordinal)];

        ReferencedShelfwise(Assemblies.Domain).ShouldBeEmpty();
        ReferencedShelfwise(Assemblies.Application).ShouldBeSubsetOf(["Shelfwise.Domain"]);
        ReferencedShelfwise(Assemblies.Infrastructure).ShouldBeSubsetOf(["Shelfwise.Application", "Shelfwise.Domain"]);
    }
}
