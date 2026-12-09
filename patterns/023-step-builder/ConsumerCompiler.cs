using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

// Compile a miniature external consumer so the exercise verifies the public API as seen by C#.
internal static class ConsumerCompiler
{
    private static readonly Lazy<MetadataReference[]> References = new(() =>
    {
        var trusted = (string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")
            ?? throw new InvalidOperationException("Runtime metadata unavailable.");
        return trusted.Split(Path.PathSeparator)
            .Append(typeof(Steps).Assembly.Location)
            .Distinct(StringComparer.Ordinal)
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToArray();
    });
    public static IReadOnlyList<string> Errors(string expression)
    {
        var source = $$"""
            using InstantPayments.Lessons.Core.Initiation;
            public static class Consumer
            {
                public static object Exercise() => {{expression}};
            }
            """;
        return CSharpCompilation.Create("Consumer", [CSharpSyntaxTree.ParseText(source)], References.Value,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)).GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.Id).ToArray();
    }
}
