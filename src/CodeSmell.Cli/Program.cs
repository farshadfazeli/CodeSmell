using System.Text.Json;
using CodeSmell.Cli;

if (args.Length == 0 || args[0] is "--help" or "-h")
{
    PrintHelp();
    return;
}

if (!string.Equals(args[0], "analyze", StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine($"Unknown command: {args[0]}");
    PrintHelp();
    Environment.ExitCode = 1;
    return;
}

if (args.Length < 2)
{
    Console.Error.WriteLine("The analyze command requires a project or solution path.");
    Environment.ExitCode = 1;
    return;
}

var inputPath = Path.GetFullPath(args[1]);
var format = "console";
string? configurationPath = null;

for (var index = 2; index < args.Length; index++)
{
    switch (args[index])
    {
        case "--format" when index + 1 < args.Length:
            format = args[++index].ToLowerInvariant();
            break;
        case "--config" when index + 1 < args.Length:
            configurationPath = Path.GetFullPath(args[++index]);
            break;
        default:
            Console.Error.WriteLine($"Unknown option: {args[index]}");
            Environment.ExitCode = 1;
            return;
    }
}

if (!File.Exists(inputPath) && !Directory.Exists(inputPath))
{
    Console.Error.WriteLine($"Input path was not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

if (format is not ("console" or "json"))
{
    Console.Error.WriteLine("Supported formats are console and json.");
    Environment.ExitCode = 1;
    return;
}

if (configurationPath is not null && !File.Exists(configurationPath))
{
    Console.Error.WriteLine($"Configuration file was not found: {configurationPath}");
    Environment.ExitCode = 1;
    return;
}

var result = new
{
    Project = Path.GetFileName(inputPath),
    Path = inputPath,
    AnalyzedFiles = 0,
    Issues = Array.Empty<object>(),
    Configuration = configurationPath
};

var loader = new ProjectAnalysisLoader();
IReadOnlyList<SourceDocument> documents;
try
{
    documents = await loader.LoadAsync(inputPath, CancellationToken.None);
}
catch (Exception exception) when (exception is InvalidOperationException or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Unable to load input: {exception.Message}");
    Environment.ExitCode = 1;
    return;
}

result = new
{
    Project = Path.GetFileName(inputPath),
    Path = inputPath,
    AnalyzedFiles = documents.Count,
    Issues = Array.Empty<object>(),
    Configuration = configurationPath
};

if (format == "json")
{
    Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
}
else
{
    Console.WriteLine($"Project: {result.Project}");
    Console.WriteLine($"Analyzed files: {result.AnalyzedFiles}");
    Console.WriteLine("Issues: 0");
}

static void PrintHelp()
{
    Console.WriteLine("CodeSmell - lightweight static analysis for C#");
    Console.WriteLine("Usage: codesmell analyze <project-or-solution> [--format console|json] [--config path]");
}
