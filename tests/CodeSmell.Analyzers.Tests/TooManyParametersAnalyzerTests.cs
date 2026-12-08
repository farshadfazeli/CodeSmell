using CodeSmell.Analyzers;
using CodeSmell.Core;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CodeSmell.Analyzers.Tests;

public sealed class TooManyParametersAnalyzerTests
{
    [Fact]
    public void ReportsMethodAboveConfiguredParameterThreshold()
    {
        var source = "public sealed class Sample { public void Process(string first, string second, string third) { } }";

        var diagnostics = Analyze(source, 2);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("TooManyParameters", diagnostic.RuleId);
        Assert.Contains("3 parameters", diagnostic.Message);
    }

    [Fact]
    public void ReportsConstructorAboveConfiguredParameterThreshold()
    {
        var source = "public sealed class Sample { public Sample(string first, string second, string third) { } }";

        var diagnostics = Analyze(source, 2);

        Assert.Single(diagnostics);
    }

    [Fact]
    public void DoesNotReportMethodAtConfiguredParameterThreshold()
    {
        var source = "public sealed class Sample { public void Process(string first, string second) { } }";

        var diagnostics = Analyze(source, 2);

        Assert.Empty(diagnostics);
    }

    private static IReadOnlyList<DiagnosticResult> Analyze(string source, int threshold)
    {
        var tree = CSharpSyntaxTree.ParseText(source, path: "Sample.cs");
        return new TooManyParametersAnalyzer().Analyze(tree, new RuleConfiguration { Threshold = threshold });
    }
}
