using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

namespace CodeSmell.Cli;

internal sealed record SourceDocument(string ProjectName, string FilePath, SyntaxTree SyntaxTree);

internal sealed class ProjectAnalysisLoader
{
    private static readonly string[] SupportedExtensions = [".cs"];

    public async Task<IReadOnlyList<SourceDocument>> LoadAsync(string inputPath, CancellationToken cancellationToken)
    {
        RegisterMsBuild();
        using var workspace = MSBuildWorkspace.Create();
        workspace.WorkspaceFailed += HandleWorkspaceFailure;

        var documents = new List<SourceDocument>();
        if (string.Equals(Path.GetExtension(inputPath), ".sln", StringComparison.OrdinalIgnoreCase))
        {
            var solution = await workspace.OpenSolutionAsync(inputPath, cancellationToken: cancellationToken);
            foreach (var project in solution.Projects.OrderBy(project => project.Name, StringComparer.OrdinalIgnoreCase))
            {
                await AddDocumentsAsync(project, documents, cancellationToken);
            }
        }
        else
        {
            var project = await workspace.OpenProjectAsync(inputPath, cancellationToken: cancellationToken);
            await AddDocumentsAsync(project, documents, cancellationToken);
        }

        return documents;
    }

    private static async Task AddDocumentsAsync(Project project, ICollection<SourceDocument> documents, CancellationToken cancellationToken)
    {
        foreach (var document in project.Documents.OrderBy(document => document.FilePath, StringComparer.OrdinalIgnoreCase))
        {
            if (!IsSupported(document.FilePath) || IsGenerated(document.FilePath))
            {
                continue;
            }

            var syntaxTree = await document.GetSyntaxTreeAsync(cancellationToken);
            if (syntaxTree is not null && document.FilePath is not null)
            {
                documents.Add(new SourceDocument(project.Name, document.FilePath, syntaxTree));
            }
        }
    }

    private static bool IsSupported(string? filePath)
    {
        return filePath is not null && SupportedExtensions.Contains(Path.GetExtension(filePath), StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsGenerated(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        return fileName.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase)
            || fileName.EndsWith(".generated.cs", StringComparison.OrdinalIgnoreCase)
            || fileName.EndsWith(".designer.cs", StringComparison.OrdinalIgnoreCase)
            || fileName.StartsWith("TemporaryGeneratedFile_", StringComparison.OrdinalIgnoreCase);
    }

    private static void RegisterMsBuild()
    {
        if (!MSBuildLocator.IsRegistered)
        {
            MSBuildLocator.RegisterDefaults();
        }
    }

    private static void HandleWorkspaceFailure(object? sender, WorkspaceDiagnosticEventArgs args)
    {
        if (args.Diagnostic.Kind == WorkspaceDiagnosticKind.Failure)
        {
            Console.Error.WriteLine(args.Diagnostic.Message);
        }
    }
}
