# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```bash
dotnet build
dotnet run --project src/ConsoleUI
dotnet test
dotnet test --filter "FullyQualifiedName~ClassName"
```

## Solution Structure

```
src/
  Domain/         # Entities, interfaces, enums — no dependencies
  Application/    # Use cases, DTOs, validators, AutoMapper profiles
  Infrastructure/ # EF Core, repositories, logging, external services
  ConsoleUI/      # Entry point, DI composition root, user interaction
tests/
  Application.Tests/
```

## Architecture Rules

- **Dependency flow:** ConsoleUI → Application → Domain. Infrastructure implements Domain interfaces and is wired in ConsoleUI.
- **Domain** has zero project references. It defines `BaseEntity` and repository interfaces.
- **Application** references only Domain. It holds use cases (services), DTOs, AutoMapper profiles, and FluentValidation validators.
- **Infrastructure** references Domain (and optionally Application). It implements repository interfaces and configures logging.
- **ConsoleUI** is the composition root — registers all DI services, runs the app.

## Key Conventions

### BaseEntity
All entities inherit `BaseEntity`:
```csharp
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

### GlobalUsings.cs
Every layer has a `GlobalUsings.cs` with its commonly used namespaces. Add new usings there rather than per-file.

### AutoMapper
Profiles live in `Application/Mappings/`. One profile per entity or feature. Register with `services.AddAutoMapper(typeof(ApplicationAssemblyMarker))`.

### FluentValidation
Validators live in `Application/Validators/`. One validator per DTO or command. Register with `services.AddValidatorsFromAssembly(...)`. Validate explicitly in the service layer before processing.

### Logging
Use `ILogger<T>` injected via constructor. Logs are written to a `.txt` file configured in Infrastructure. Use appropriate levels: `LogInformation` for normal flow, `LogWarning` for recoverable issues, `LogError` for failures.

### XML Documentation
All public types and members must have `<summary>` XML doc comments. No redundant or obvious comments.

### Testing
- Framework: xUnit with Arrange-Act-Assert pattern.
- Mock dependencies with `Moq`.
- Use `FluentAssertions` for assertions.
- Test name format: `MethodName_StateUnderTest_ExpectedBehavior`.
- Each test is fully independent — no shared mutable state.

## C# 14 / .NET 10 Usage

Prefer modern language features where they improve clarity:
- Primary constructors for services and validators
- Collection expressions (`[item1, item2]`)
- Pattern matching over type checks
- `required` properties on DTOs
- `record` or `record struct` for immutable DTOs
