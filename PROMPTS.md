# PROMPTS.md

A record of all key prompts used during the development of the **Practical-35 Student Management Console Application**, along with a reflection on where Claude Code helped and where it needed correction.

---

## Prompts

### 1. Create Reusable Project-Level Skills

> Create two reusable project-level skills for my .NET projects inside the `.claude/skills` directory.
>
> Skill 1: `dotnet-architecture-review`
> Purpose: Review C# and .NET projects for architecture and code quality.
>
> Skill 2: `xunit-test-generator`
> Purpose: Generate high-quality xUnit tests following .NET testing best practices.
>
> Requirements: Create the proper folder structure under `.claude/skills`. Create a `SKILL.md` file for each skill. Follow the latest Claude Code skill format. Write files directly to the file system.

---

### 2. Create a Project-Level Hook

> Create a project-level hook.
>
> - Event: PostToolUse
> - Matcher: Edit|Write|MultiEdit
> - Command: dotnet build
>
> Purpose: Automatically build the solution whenever files are created or modified so compilation errors are detected immediately.
>
> Task: Update the `.claude/settings.json` file with the appropriate hook configuration.

---

### 3. Initialize CLAUDE.md

> `/init`

*(Invoked the built-in init skill to analyse the project and generate a CLAUDE.md.)*

---

### 4. Create CLAUDE.md with Project Requirements

> Act as a Senior .NET Architect and C# Developer.
>
> Create a project-level CLAUDE.md file for this repository.
>
> - Language: C#, Framework: .NET 10
> - Architecture: Domain, Application, Infrastructure, ConsoleUI
>
> Requirements: Use C# 14 and .NET 10 features, Clean Architecture, SOLID principles, BaseEntity, AutoMapper, FluentValidation, built-in ILogger, file logging, GlobalUsings.cs per layer, XML documentation comments, xUnit with AAA pattern. Keep design simple and beginner-friendly. Generate production-quality code.

---

### 5. Design Architecture & Implementation Plan

> Act as a Senior .NET Architect and C# Developer.
>
> Design the complete architecture and create a step-by-step implementation plan before writing any code.
>
> Functional requirements: Student entity with Id, Name, Email, EnrollmentDate, and Grade. StudentService with Add, GetAll, GetById, UpdateGrade, and Delete. In-memory List storage. Menu-driven console UI. At least 5 xUnit tests.
>
> Format: Provide solution structure, folder structure, layer responsibilities, class responsibilities, method list, validation strategy, mapping strategy, logging strategy, testing strategy, development order, step-by-step roadmap, and edge cases.
>
> Constraints: Do not generate code. Do not create files. Wait for approval before implementation.

---

### 6. Refine Architecture Plan

> The proposed architecture looks good overall. Before implementation, I want a few refinements.
>
> 1. Move `BaseEntity` into `Domain/Common/BaseEntity.cs` instead of `Domain/Entities`.
> 2. Introduce Generic Repository support: `IGenericRepository` and `IStudentRepository : IGenericRepository` in Domain; `GenericRepository` and `InMemoryStudentRepository` in Infrastructure.
> 3. Keep AutoMapper, FluentValidation, file logging, and GlobalUsings.
>
> Task: Update the architecture and implementation plan accordingly. Only modify the affected sections. Do not generate code. Wait for approval.

---

### 7. Create Todo List for Implementation Plan

> Can you create one todo list for the implementation plan?

---

### 8. Begin Implementation

> *(Approved the plan via ExitPlanMode — implementation started.)*

---

### 9. Test Logging

> Test my ConsoleUI application for logging something into the log file.

---

### 10. Run Architecture Review Skill

> Use the `dotnet-architecture-review` skill and check the architecture.

---

### 11. Generate Additional Tests

> Generate 2 more additional tests using the `xunit-test-generator` skill.

---

## Reflection

### Where Claude Helped

- **Architecture design** —
Claude helped me design the project before writing any code. It suggested a clean structure with Domain, Application, Infrastructure, and ConsoleUI layers and provided a clear step-by-step implementation roadmap.
- **Boilerplate generation** — 
Claude quickly generated entities, DTOs, validators, AutoMapper profiles, repositories, logging classes, and dependency injection setup while following the rules defined in CLAUDE.md.
- **PostToolUse hook** — 
I configured a dotnet build hook that ran after every file modification. This helped catch compilation errors immediately instead of discovering them later.
- **Skill creation** — 
Created two reusable project-level skills (`dotnet-architecture-review`, `xunit-test-generator`) which made code review and test generation easier.
- **Architecture review** — 
The architecture review skill pointed out several issues and suggested improvements, such as validation problems and better exception handling, which helped improve the overall quality of the project.
- **Test generation** — 
Claude generated xUnit tests following the Arrange-Act-Assert pattern and also helped identify missing test scenarios.

---

- Features like CLAUDE.md, custom skills, and hooks improve consistency and reduce repetitive instructions.