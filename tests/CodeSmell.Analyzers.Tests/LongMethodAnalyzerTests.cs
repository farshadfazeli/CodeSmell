using CodeSmell.Analyzers;
using CodeSmell.Core;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CodeSmell.Analyzers.Tests;

public sealed class LongMethodAnalyzerTests
{
    [Fact]
    public void ReportsMethodAboveConfiguredStatementThreshold()
    {
        var source = """
            public sealed class Sample
            {
                public void Process()
                {
                    var first = 1;
                    var second = 2;
                    var third = 3;
                }
            }
            """;

        var diagnostics = Analyze(source, 2);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("LongMethod", diagnostic.RuleId);
        Assert.Contains("Process", diagnostic.Message);
        Assert.Equal(3, diagnostic.Location.StartLine);
    }

    [Fact]
    public void DoesNotReportMethodAtConfiguredStatementThreshold()
    {
        var source = """
            public sealed class Sample
            {
                public void Process()
                {
                    var first = 1;
                    var second = 2;
                }
            }
            """;

        var diagnostics = Analyze(source, 2);

        Assert.Empty(diagnostics);
    }

    [Fact]
    public void ReportsExpressionBodiedMethodAsOneStatement()
    {
        var source = "public sealed class Sample { public int Get() => 42; }";

        var diagnostics = Analyze(source, 0);

        Assert.Single(diagnostics);
    }

    private static IReadOnlyList<DiagnosticResult> Analyze(string source, int threshold)
    {
        var tree = CSharpSyntaxTree.ParseText(source, path: "Sample.cs");
        return new LongMethodAnalyzer().Analyze(tree, new RuleConfiguration { Threshold = threshold });
    }
}
