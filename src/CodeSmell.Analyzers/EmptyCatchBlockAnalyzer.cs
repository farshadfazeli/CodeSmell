using CodeSmell.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CodeSmell.Analyzers;

public sealed class EmptyCatchBlockAnalyzer : ICodeSmellAnalyzer
{
    public RuleMetadata Metadata { get; } = new(
        "EmptyCatchBlock",
        "Empty Catch Block",
        "Detects catch blocks that contain no statements.",
        CodeSmell.Core.DiagnosticSeverity.Warning);

    public IReadOnlyList<DiagnosticResult> Analyze(SyntaxTree syntaxTree, RuleConfiguration configuration)
    {
        var diagnostics = new List<DiagnosticResult>();
        foreach (var catchClause in syntaxTree.GetRoot().DescendantNodes().OfType<CatchClauseSyntax>())
        {
            if (catchClause.Block.Statements.Count == 0)
            {
                diagnostics.Add(CreateDiagnostic(catchClause));
            }
        }

        return diagnostics;
    }

    private DiagnosticResult CreateDiagnostic(CatchClauseSyntax catchClause)
    {
        var location = catchClause.GetLocation().GetLineSpan();
        return new DiagnosticResult(
            Metadata.Id,
            Metadata.Title,
            "Catch block is empty and silently ignores the exception.",
            Metadata.DefaultSeverity,
            new SourceLocation(
                location.Path,
                location.StartLinePosition.Line + 1,
                location.StartLinePosition.Character + 1,
                location.EndLinePosition.Line + 1,
                location.EndLinePosition.Character + 1));
    }
}
