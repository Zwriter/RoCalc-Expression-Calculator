# RoCalc Constitution

Adapted from the RoPlate constitution (v2.0.0). The main change: the user interface is in Romanian, the code is in English.

## Core Principles

### I. SOLID Design Is Mandatory

All production code MUST follow the SOLID principles. Responsibilities MUST be cohesive, dependencies MUST be
abstractions where substitution or isolation is required (for example `ILexer`, `IParser`, `IEvaluator`), and
changes MUST avoid forcing unrelated consumers to depend on unused behavior. Exceptions require a written
rationale in the change review.

### II. Object-Oriented, UI-Independent Core

`Expr.Core` MUST remain a class library with no reference to Avalonia or any other UI framework, so it can be
used from a console app or from tests (specification §5, "Separare"). Bad user input (lexing, parsing,
evaluation) MUST be reported with `ParseError`, which carries an `ErrorKind`, a 1-based position and a
Romanian message ready for display. Any other exception is a programming error.

### III. Clear, Usable Avalonia Interface (MVVM)

The interface MUST follow MVVM with `CommunityToolkit.Mvvm`: logic lives in view models, and code-behind is
allowed only for drawing and mouse handling (`ParseTreeCanvas`). The UI MUST reach Core only through
`ExpressionAnalyzer` and the public types of contract 01. User flows MUST follow established UX principles:
clear hierarchy, keyboard support, actionable error messages with the position marked, and no freezing on
any input. Nonterminals and terminals MUST NOT be told apart by color alone (use shape or outline).
UI changes MUST be checked at the minimum window size (800 × 520).

### IV. Language

- Class, method and identifier names, comments, commit messages and documentation MUST be in English.
- All visible UI text and all error messages MUST be in Romanian (specification §5, "Limbă").
- Error texts MUST live only in `Expr.Core/Errors/ErrorMessages.cs`. UI text MUST live only in `.axaml`
  files and view models. No Romanian text anywhere else in the code.
- Grammar notation (`E`, `T`, `F`, `n`, `→`) is notation, not language, and stays as in the specification.

### V. Small, Reusable, Non-Duplicated Code

Production C# source files MUST remain at or below 250 lines of code, excluding blank lines and comments.
XAML views SHOULD be split into user controls when they grow. Shared behavior MUST have one authoritative
implementation: for example both screens use the same `ExpressionAnalyzer`, and both trees use the same
`TreeLayout`. Do not compress code to meet the limit; refactor by responsibility instead.

### VI. .NET Coding Conventions and Formatting

`PascalCase` for types, members and constants, `camelCase` for locals and parameters, `_camelCase` for private
fields, one public type per file, file-scoped namespaces matching the folders, `using` directives inside the
namespace. Nullable reference types MUST be enabled everywhere. New warnings MUST be fixed, not suppressed.
All code MUST pass `dotnet format --verify-no-changes`.

## Architecture and Scope Constraints

The solution keeps the layout from specification §7: `src/Expr.Core` (class library), `src/Expr.App`
(Avalonia on .NET 10), `tests/Expr.Tests` (xUnit + Shouldly). Dependencies flow one way: `Expr.App` and
`Expr.Tests` reference `Expr.Core`, never the reverse. Numbers use `decimal`. Objects are composed by hand in
`App.OnFrameworkInitializationCompleted`; no DI container without a contract change. Out of scope
(specification §1): LL(1)/LR tables and parser generators.

### Contracts and Ownership

The contracts in `public/docs/plan/contracts/` are the authoritative interface between team members. Public
signatures, behavior rules and messages MUST match them. A contract changes only through a pull request that
also updates its `.md` file and is approved by the other two members. Every folder has one owner (see the
plan); others change it only through a pull request approved by that owner. Until a dependency is ready,
consumers work against `tests/Expr.Tests/Fixtures/SampleTrees.cs` or fakes.

## Development Workflow and Quality Gates

`main` MUST always build and pass all tests. Each task has its own branch (`a/a-02-parser`, `b/b-03-layout`,
`c/c-03-canvas`) and is merged through a small pull request reviewed by at least one other member. Before
opening a pull request, `dotnet build`, `dotnet test` and `dotnet format --verify-no-changes` MUST succeed.
New Core behavior and bug fixes MUST have tests; tests assert on `ErrorKind` and position, and only
`ErrorMessagesTests` asserts on message text. Line coverage of `Expr.Core` MUST stay at or above 70% from
milestone M2 on. Tests written ahead of their implementation use `Skip = Pending.Xnn`; the task that
implements them removes the `Skip`. Every commit MUST carry its real author so each member's contribution is
visible in the README.

## Governance

This constitution supersedes conflicting project practices. Amendments MUST update this file, state the
reason, and be approved by the whole team. Versioning follows semantic versioning.

**Version**: 1.0.0 | **Ratified**: 2026-12-06
