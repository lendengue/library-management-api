using System.Reflection;
using Shelfwise.Domain.Abstractions;

namespace Shelfwise.ArchitectureTests;

/// <summary>
/// The production assemblies under test, resolved once.
/// </summary>
internal static class Assemblies
{
    public static readonly Assembly Domain = typeof(Entity<>).Assembly;

    // Application and Infrastructure have no public types yet; load them by name.
    public static readonly Assembly Application = Assembly.Load("Shelfwise.Application");

    public static readonly Assembly Infrastructure = Assembly.Load("Shelfwise.Infrastructure");

    public static readonly Assembly Api = typeof(Program).Assembly;

    public const string DomainNamespace = "Shelfwise.Domain";
    public const string ApplicationNamespace = "Shelfwise.Application";
    public const string InfrastructureNamespace = "Shelfwise.Infrastructure";
    public const string ApiNamespace = "Shelfwise.Api";
}
