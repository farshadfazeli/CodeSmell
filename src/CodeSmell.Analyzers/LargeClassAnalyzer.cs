using CodeSmell.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeSmell.Analyzers;

public sealed class LargeClassAnalyzer : ICodeSmellAnalyzer
{
    private const int DefaultThreshold = 20;

    public RuleMetadata Metadata { get; } = new(
        "LargeClass",
        "Large Class",
        "Detects classes containing too many members.",
        CodeSmell.Core.DiagnosticSeverity.Warning);

    public IReadOnlyList<DiagnosticResult> Analyze(SyntaxTree syntaxTree, RuleConfiguration configuration)
    {
        var threshold = configuration.Threshold.GetValueOrDefault(DefaultThreshold);
        if (threshold < 0)
        {
            return [];
        }

        var diagnostics = new List<DiagnosticResult>();
        foreach (var classDeclaration in syntaxTree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            var memberCount = classDeclaration.Members.Count;
            if (memberCount > threshold)
            {
                diagnostics.Add(CreateDiagnostic(classDeclaration, memberCount, threshold));
            }
        }

        return diagnostics;
    }

    private DiagnosticResult CreateDiagnostic(ClassDeclarationSyntax classDeclaration, int memberCount, int threshold)
    {
        var location = classDeclaration.GetLocation().GetLineSpan();
        return new DiagnosticResult(
            Metadata.Id,
            Metadata.Title,
            $"Class '{classDeclaration.Identifier.ValueText}' contains {memberCount} members; the configured limit is {threshold}.",
            Metadata.DefaultSeverity,
            new SourceLocation(
                location.Path,
                location.StartLinePosition.Line + 1,
                location.StartLinePosition.Character + 1,
                location.EndLinePosition.Line + 1,
                location.EndLinePosition.Character + 1));
    }
}
