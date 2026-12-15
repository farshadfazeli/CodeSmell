using CodeSmell.Analyzers;
using CodeSmell.Core;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CodeSmell.Analyzers.Tests;

public sealed class EmptyCatchBlockAnalyzerTests
{
    [Fact]
    public void ReportsCatchWithNoStatements()
    {
        var source = "public sealed class Sample { public void Process() { try { } catch { } } }";

        var diagnostics = Analyze(source);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("EmptyCatchBlock", diagnostic.RuleId);
        Assert.Contains("empty", diagnostic.Message);
    }

    [Fact]
    public void DoesNotReportCatchWithMeaningfulStatement()
    {
        var source = "public sealed class Sample { public void Process() { try { } catch (System.Exception exception) { _ = exception; } } }";

        var diagnostics = Analyze(source);

        Assert.Empty(diagnostics);
    }

    [Fact]
    public void IgnoresWhitespaceAndCommentsInsideCatch()
    {
        var source = """
            public sealed class Sample
            {
                public void Process()
                {
                    try
                    {
                    }
                    catch
                    {
                        // Intentionally ignored for this sample.
                    }
                }
            }
            """;

        var diagnostics = Analyze(source);

        Assert.Single(diagnostics);
    }

    private static IReadOnlyList<DiagnosticResult> Analyze(string source)
    {
        var tree = CSharpSyntaxTree.ParseText(source, path: "Sample.cs");
        return new EmptyCatchBlockAnalyzer().Analyze(tree, new RuleConfiguration());
    }
}
