using CodeSmell.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeSmell.Analyzers;

public sealed class HighCyclomaticComplexityAnalyzer : ICodeSmellAnalyzer
{
    private const int DefaultThreshold = 10;

    public RuleMetadata Metadata { get; } = new(
        "HighCyclomaticComplexity",
        "High Cyclomatic Complexity",
        "Detects methods with too many independent execution paths.",
        CodeSmell.Core.DiagnosticSeverity.Warning);

    public IReadOnlyList<DiagnosticResult> Analyze(SyntaxTree syntaxTree, RuleConfiguration configuration)
    {
        var threshold = configuration.Threshold.GetValueOrDefault(DefaultThreshold);
        if (threshold < 1)
        {
            return [];
        }

        var diagnostics = new List<DiagnosticResult>();
        foreach (var method in syntaxTree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            var complexity = CalculateComplexity(method);
            if (complexity > threshold)
            {
                diagnostics.Add(CreateDiagnostic(method, complexity, threshold));
            }
        }

        return diagnostics;
    }

    private static int CalculateComplexity(MethodDeclarationSyntax method)
    {
        var complexity = 1;
        var body = method.Body ?? (SyntaxNode?)method.ExpressionBody;
        if (body is null)
        {
            return complexity;
        }

        foreach (var node in body.DescendantNodes())
        {
            complexity += node switch
            {
                IfStatementSyntax => 1,
                ForStatementSyntax => 1,
                ForEachStatementSyntax => 1,
                ForEachVariableStatementSyntax => 1,
                WhileStatementSyntax => 1,
                DoStatementSyntax => 1,
                SwitchSectionSyntax switchSection => switchSection.Labels.Count,
                ConditionalExpressionSyntax => 1,
                BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.LogicalAndExpression)
                    || binary.IsKind(SyntaxKind.LogicalOrExpression) => 1,
                SwitchExpressionArmSyntax => 1,
                _ => 0
            };
        }

        return complexity;
    }

    private DiagnosticResult CreateDiagnostic(MethodDeclarationSyntax method, int complexity, int threshold)
    {
        var location = method.GetLocation().GetLineSpan();
        return new DiagnosticResult(
            Metadata.Id,
            Metadata.Title,
            $"Method '{method.Identifier.ValueText}' has cyclomatic complexity {complexity}; the configured limit is {threshold}.",
            Metadata.DefaultSeverity,
            new SourceLocation(
                location.Path,
                location.StartLinePosition.Line + 1,
                location.StartLinePosition.Character + 1,
                location.EndLinePosition.Line + 1,
                location.EndLinePosition.Character + 1));
    }
}
