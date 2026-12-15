using CodeSmell.Analyzers;
using CodeSmell.Core;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CodeSmell.Analyzers.Tests;

public sealed class DuplicateCodeAnalyzerTests
{
    [Fact]
    public void ReportsRepeatedNormalizedTokenSequence()
    {
        var source = """
            public sealed class Sample
            {
                public int First(int value)
                {
                    var total = value + 1;
                    total = total * 2;
                    total = total - 3;
                    total = total / 4;
                    return total;
                }

                public int Second(int input)
                {
                    var result = input + 10;
                    result = result * 20;
                    result = result - 30;
                    result = result / 40;
                    return result;
                }
            }
            """;

        var diagnostics = Analyze(source, 15);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("DuplicateCode", diagnostic.RuleId);
        Assert.Contains("15-token", diagnostic.Message);
    }

    [Fact]
    public void DoesNotReportDifferentTokenSequence()
    {
        var source = "public sealed class Sample { public int First(int value) { return value + 1; } public int Second(int value) { return value * 2; } }";

        var diagnostics = Analyze(source, 5);

        Assert.Empty(diagnostics);
    }

    [Fact]
    public void DoesNotReportOverlappingWindowsRepeatedly()
    {
        var source = """
            public sealed class Sample
            {
                public int First(int value)
                {
                    var total = value + 1;
                    total = total * 2;
                    total = total - 3;
                    return total;
                }

                public int Second(int input)
                {
                    var result = input + 10;
                    result = result * 20;
                    result = result - 30;
                    return result;
                }
            }
            """;

        var diagnostics = Analyze(source, 8);

        Assert.Single(diagnostics);
    }

    private static IReadOnlyList<DiagnosticResult> Analyze(string source, int minimumTokens)
    {
        var tree = CSharpSyntaxTree.ParseText(source, path: "Sample.cs");
        return new DuplicateCodeAnalyzer().Analyze(tree, new RuleConfiguration { MinimumTokens = minimumTokens });
    }
}
