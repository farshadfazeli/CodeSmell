# CodeSmell

CodeSmell is a lightweight static code analysis tool for C# projects. It is built on .NET 8 and is designed to provide a small, extensible foundation for Roslyn-based code quality rules.

## Status

The repository currently contains the initial architecture and command-line foundation. Analysis rules and project loading are being added incrementally.

## Projects

- `CodeSmell.Core` contains diagnostics, rule metadata, configuration models, and analyzer contracts.
- `CodeSmell.Analyzers` contains independent code smell implementations.
- `CodeSmell.Cli` provides the command-line entry point.

## Build

```bash
dotnet build CodeSmell.sln
```

## Usage

```bash
dotnet run --project src/CodeSmell.Cli -- analyze ./MyProject.sln
dotnet run --project src/CodeSmell.Cli -- analyze ./MyProject.sln --format json --config codesmell.json
```

## License

This project is released under the MIT License.
