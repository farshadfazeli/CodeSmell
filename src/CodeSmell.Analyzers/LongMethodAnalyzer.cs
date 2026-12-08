using CodeSmell.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeSmell.Analyzers;

public sealed class LongMethodAnalyzer : ICodeSmellAnalyzer
{
    private const int DefaultThreshold = 40;

    public RuleMetadata Metadata { get; } = new(
        "LongMethod",
        "Long Method",
        "Detects methods containing too many executable statements.",
        CodeSmell.Core.DiagnosticSeverity.Warning);

    public IReadOnlyList<DiagnosticResult> Analyze(SyntaxTree syntaxTree, RuleConfiguration configuration)
    {
        var threshold = configuration.Threshold.GetValueOrDefault(DefaultThreshold);
        if (threshold < 0)
        {
            return [];
        }

        var diagnostics = new List<DiagnosticResult>();
        foreach (var method in syntaxTree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            var statementCount = method.Body?.DescendantNodes().OfType<StatementSyntax>().Count() ?? 0;
            statementCount += method.ExpressionBody is null ? 0 : 1;
            if (statementCount > threshold)
            {
                diagnostics.Add(CreateDiagnostic(method, statementCount, threshold));
            }
        }

        return diagnostics;
    }

    private DiagnosticResult CreateDiagnostic(MethodDeclarationSyntax method, int statementCount, int threshold)
    {
        return new DiagnosticResult(
            Metadata.Id,
            Metadata.Title,
            $"Method '{method.Identifier.ValueText}' contains {statementCount} executable statements; the configured limit is {threshold}.",
            Metadata.DefaultSeverity,
            CreateLocation(method.GetLocation()));
    }

    private static SourceLocation CreateLocation(Location location)
    {
        var span = location.GetLineSpan();
        return new SourceLocation(
            span.Path,
            span.StartLinePosition.Line + 1,
            span.StartLinePosition.Character + 1,
            span.EndLinePosition.Line + 1,
            span.EndLinePosition.Character + 1);
    }
}
