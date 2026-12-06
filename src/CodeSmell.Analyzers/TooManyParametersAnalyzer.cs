using CodeSmell.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeSmell.Analyzers;

public sealed class TooManyParametersAnalyzer : ICodeSmellAnalyzer
{
    private const int DefaultThreshold = 5;

    public RuleMetadata Metadata { get; } = new(
        "TooManyParameters",
        "Too Many Parameters",
        "Detects methods and constructors with too many parameters.",
        CodeSmell.Core.DiagnosticSeverity.Warning);

    public IReadOnlyList<DiagnosticResult> Analyze(SyntaxTree syntaxTree, RuleConfiguration configuration)
    {
        var threshold = configuration.Threshold.GetValueOrDefault(DefaultThreshold);
        if (threshold < 1)
        {
            return [];
        }

        var diagnostics = new List<DiagnosticResult>();
        var root = syntaxTree.GetRoot();
        foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            AddDiagnosticIfNeeded(diagnostics, method.Identifier.ValueText, method.ParameterList, method.GetLocation(), threshold);
        }

        foreach (var constructor in root.DescendantNodes().OfType<ConstructorDeclarationSyntax>())
        {
            AddDiagnosticIfNeeded(diagnostics, constructor.Identifier.ValueText, constructor.ParameterList, constructor.GetLocation(), threshold);
        }

        return diagnostics;
    }

    private void AddDiagnosticIfNeeded(
        ICollection<DiagnosticResult> diagnostics,
        string memberName,
        ParameterListSyntax parameters,
        Location location,
        int threshold)
    {
        if (parameters.Parameters.Count <= threshold)
        {
            return;
        }

        var sourceLocation = location.GetLineSpan();
        diagnostics.Add(new DiagnosticResult(
            Metadata.Id,
            Metadata.Title,
            $"Member '{memberName}' has {parameters.Parameters.Count} parameters; the configured limit is {threshold}.",
            Metadata.DefaultSeverity,
            new SourceLocation(
                sourceLocation.Path,
                sourceLocation.StartLinePosition.Line + 1,
                sourceLocation.StartLinePosition.Character + 1,
                sourceLocation.EndLinePosition.Line + 1,
                sourceLocation.EndLinePosition.Character + 1)));
    }
}
