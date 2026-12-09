using CodeSmell.Analyzers;
using CodeSmell.Core;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CodeSmell.Analyzers.Tests;

public sealed class LargeClassAnalyzerTests
{
    [Fact]
    public void ReportsClassAboveConfiguredMemberThreshold()
    {
        var source = """
            public sealed class Sample
            {
                public int First { get; set; }
                public int Second { get; set; }
                public void Process() { }
            }
            """;

        var diagnostics = Analyze(source, 2);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("LargeClass", diagnostic.RuleId);
        Assert.Contains("Sample", diagnostic.Message);
        Assert.Equal(1, diagnostic.Location.StartLine);
    }

    [Fact]
    public void DoesNotReportClassAtConfiguredMemberThreshold()
    {
        var source = "public sealed class Sample { public int First { get; set; } public void Process() { } }";

        var diagnostics = Analyze(source, 2);

        Assert.Empty(diagnostics);
    }

    [Fact]
    public void ReportsNestedClassIndependently()
    {
        var source = "public sealed class Outer { public sealed class Inner { public int First; public int Second; } }";

        var diagnostics = Analyze(source, 1);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Contains("Inner", diagnostic.Message);
    }

    private static IReadOnlyList<DiagnosticResult> Analyze(string source, int threshold)
    {
        var tree = CSharpSyntaxTree.ParseText(source, path: "Sample.cs");
        return new LargeClassAnalyzer().Analyze(tree, new RuleConfiguration { Threshold = threshold });
    }
}
