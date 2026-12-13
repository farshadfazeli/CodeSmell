using CodeSmell.Analyzers;
using CodeSmell.Core;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CodeSmell.Analyzers.Tests;

public sealed class HighCyclomaticComplexityAnalyzerTests
{
    [Fact]
    public void ReportsMethodAboveConfiguredComplexityThreshold()
    {
        var source = """
            public sealed class Sample
            {
                public void Process(bool first, bool second, bool third)
                {
                    if (first && second)
                    {
                        return;
                    }

                    if (third)
                    {
                        return;
                    }
                }
            }
            """;

        var diagnostics = Analyze(source, 3);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("HighCyclomaticComplexity", diagnostic.RuleId);
        Assert.Contains("complexity 4", diagnostic.Message);
    }

    [Fact]
    public void DoesNotReportMethodAtConfiguredComplexityThreshold()
    {
        var source = "public sealed class Sample { public void Process(bool value) { if (value) { return; } } }";

        var diagnostics = Analyze(source, 2);

        Assert.Empty(diagnostics);
    }

    [Fact]
    public void CountsLoopsSwitchCasesConditionalExpressionsAndLogicalOperatorsOnce()
    {
        var source = """
            public sealed class Sample
            {
                public int Process(int value, bool first, bool second)
                {
                    for (var index = 0; index < value; index++)
                    {
                        if (first || second)
                        {
                            return value > 0 ? 1 : 2;
                        }
                    }

                    switch (value)
                    {
                        case 1:
                        case 2:
                            return 3;
                        default:
                            return 4;
                    }
                }
            }
            """;

        var diagnostics = Analyze(source, 8);

        Assert.Empty(diagnostics);
        Assert.Single(Analyze(source, 7));
    }

    private static IReadOnlyList<DiagnosticResult> Analyze(string source, int threshold)
    {
        var tree = CSharpSyntaxTree.ParseText(source, path: "Sample.cs");
        return new HighCyclomaticComplexityAnalyzer().Analyze(tree, new RuleConfiguration { Threshold = threshold });
    }
}
