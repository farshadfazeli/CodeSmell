namespace CodeSmell.Core;

using Microsoft.CodeAnalysis;

public enum DiagnosticSeverity
{
    Info,
    Warning,
    Error
}

public sealed record SourceLocation(string FilePath, int StartLine, int StartColumn, int EndLine, int EndColumn);

public sealed record DiagnosticResult(
    string RuleId,
    string RuleTitle,
    string Message,
    DiagnosticSeverity Severity,
    SourceLocation Location);

public sealed record RuleMetadata(string Id, string Title, string Description, DiagnosticSeverity DefaultSeverity);

public sealed class RuleConfiguration
{
    public bool Enabled { get; init; } = true;
    public int? Threshold { get; init; }
    public int? MinimumTokens { get; init; }
}

public sealed class AnalysisConfiguration
{
    public Dictionary<string, RuleConfiguration> Rules { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}

public interface ICodeSmellAnalyzer
{
    RuleMetadata Metadata { get; }
    IReadOnlyList<DiagnosticResult> Analyze(SyntaxTree syntaxTree, RuleConfiguration configuration);
}
