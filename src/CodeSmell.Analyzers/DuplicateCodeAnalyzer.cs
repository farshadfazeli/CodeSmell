using CodeSmell.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace CodeSmell.Analyzers;

public sealed class DuplicateCodeAnalyzer : ICodeSmellAnalyzer
{
    private const int DefaultMinimumTokens = 30;

    public RuleMetadata Metadata { get; } = new(
        "DuplicateCode",
        "Duplicate Code",
        "Detects repeated token sequences across methods and constructors.",
        CodeSmell.Core.DiagnosticSeverity.Warning);

    public IReadOnlyList<DiagnosticResult> Analyze(SyntaxTree syntaxTree, RuleConfiguration configuration)
    {
        var minimumTokens = configuration.MinimumTokens.GetValueOrDefault(DefaultMinimumTokens);
        if (minimumTokens < 1)
        {
            return [];
        }

        var firstOccurrenceBySequence = new Dictionary<string, TokenWindow>(StringComparer.Ordinal);
        var reportedLocations = new List<TextSpan>();
        var reportedMembers = new HashSet<AnalysisMember>();
        var diagnostics = new List<DiagnosticResult>();

        foreach (var member in GetMembers(syntaxTree))
        {
            if (member.NormalizedTokens.Count < minimumTokens)
            {
                continue;
            }

            for (var index = 0; index <= member.NormalizedTokens.Count - minimumTokens; index++)
            {
                var sequence = string.Join('\u001f', member.NormalizedTokens.Skip(index).Take(minimumTokens));
                var window = new TokenWindow(member, index, minimumTokens);
                if (!firstOccurrenceBySequence.TryGetValue(sequence, out var firstOccurrence))
                {
                    firstOccurrenceBySequence[sequence] = window;
                    continue;
                }

                if (firstOccurrence.Member == member || reportedMembers.Contains(member) || OverlapsReported(window, reportedLocations))
                {
                    continue;
                }

                diagnostics.Add(CreateDiagnostic(window, firstOccurrence, minimumTokens));
                reportedLocations.Add(window.Span);
                reportedMembers.Add(member);
            }
        }

        return diagnostics;
    }

    private static IEnumerable<AnalysisMember> GetMembers(SyntaxTree syntaxTree)
    {
        return syntaxTree.GetRoot()
            .DescendantNodes()
            .Where(node => node is MethodDeclarationSyntax { Body: not null }
                or ConstructorDeclarationSyntax { Body: not null })
            .Select(CreateAnalysisMember);
    }

    private static AnalysisMember CreateAnalysisMember(SyntaxNode member)
    {
        var body = member switch
        {
            MethodDeclarationSyntax method => method.Body!,
            ConstructorDeclarationSyntax constructor => constructor.Body!,
            _ => throw new InvalidOperationException("Unsupported member type.")
        };
        var tokens = body.DescendantTokens()
            .Where(token => !token.IsKind(SyntaxKind.OpenBraceToken) && !token.IsKind(SyntaxKind.CloseBraceToken))
            .ToArray();
        return new AnalysisMember(member, tokens, tokens.Select(NormalizeToken).ToArray());
    }

    private static string NormalizeToken(SyntaxToken token)
    {
        if (token.IsKind(SyntaxKind.IdentifierToken))
        {
            return "identifier";
        }

        if (token.Kind().ToString().EndsWith("LiteralToken", StringComparison.Ordinal))
        {
            return "literal";
        }

        return token.Text;
    }

    private static bool OverlapsReported(TokenWindow window, IEnumerable<TextSpan> reportedLocations)
    {
        return reportedLocations.Any(location => location.IntersectsWith(window.Span));
    }

    private DiagnosticResult CreateDiagnostic(TokenWindow window, TokenWindow firstOccurrence, int minimumTokens)
    {
        var lineSpan = window.Member.Node.SyntaxTree!.GetLineSpan(window.Span);
        var firstLineSpan = firstOccurrence.Member.Node.SyntaxTree!.GetLineSpan(firstOccurrence.Span);
        return new DiagnosticResult(
            Metadata.Id,
            Metadata.Title,
            $"This code duplicates a {minimumTokens}-token sequence first found at line {firstLineSpan.StartLinePosition.Line + 1}.",
            Metadata.DefaultSeverity,
            new SourceLocation(
                lineSpan.Path,
                lineSpan.StartLinePosition.Line + 1,
                lineSpan.StartLinePosition.Character + 1,
                lineSpan.EndLinePosition.Line + 1,
                lineSpan.EndLinePosition.Character + 1));
    }

    private sealed record AnalysisMember(
        SyntaxNode Node,
        IReadOnlyList<SyntaxToken> Tokens,
        IReadOnlyList<string> NormalizedTokens);

    private sealed record TokenWindow(AnalysisMember Member, int StartIndex, int Length)
    {
        public TextSpan Span => TextSpan.FromBounds(
            Member.Tokens[StartIndex].SpanStart,
            Member.Tokens[StartIndex + Length - 1].Span.End);
    }
}
