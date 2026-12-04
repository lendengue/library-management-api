using System.Reflection;
using System.Runtime.CompilerServices;
using TestResult = NetArchTest.Rules.TestResult;

namespace Shelfwise.ArchitectureTests;

/// <summary>
/// Reflection helpers for rules that NetArchTest cannot express.
/// </summary>
internal static class TypeInspection
{
    private const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;

    /// <summary>Concrete (non-compiler-generated) types defined in <paramref name="assembly"/>.</summary>
    public static IReadOnlyList<Type> TypesIn(Assembly assembly) =>
        [.. assembly.GetTypes().Where(t => !t.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false))];

    /// <summary>True when <paramref name="type"/> is, or derives from, a closed form of <paramref name="openGeneric"/>.</summary>
    public static bool DerivesFromGeneric(Type type, Type openGeneric)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == openGeneric)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>True for <c>record</c> classes and <c>record struct</c>s.</summary>
    public static bool IsRecord(Type type) =>
        type.GetMethod("PrintMembers", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            ?.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false) == true;

    /// <summary>Public properties with a public <c>set</c> (or <c>init</c>, unless allowed) accessor.</summary>
    public static IEnumerable<string> PublicSetters(Type type, bool allowInit) =>
        type.GetProperties(PublicInstance)
            .Where(p => p.SetMethod is { IsPublic: true } setter && !(allowInit && IsInitOnly(setter)))
            .Select(p => $"{type.FullName}.{p.Name}");

    /// <summary>Public instance fields that are not <c>readonly</c>.</summary>
    public static IEnumerable<string> PublicMutableFields(Type type) =>
        type.GetFields(PublicInstance)
            .Where(f => !f.IsInitOnly)
            .Select(f => $"{type.FullName}.{f.Name}");

    /// <summary>Message listing the types that broke a NetArchTest rule.</summary>
    public static string Describe(TestResult result) =>
        "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []);

    private static bool IsInitOnly(MethodInfo setter) =>
        setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit));
}
