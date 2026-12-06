# RoCalc · Expression Calculator

**Write an arithmetic expression and watch it become tokens, a derivation tree and a result.**
A teaching tool for the Formal Languages and Automata lab, built with .NET 10 and Avalonia.
Sibling project of [RoPlate](https://github.com/Zwriter/RoPlate) (DFA simulator).

> **Status:** scaffold. The solution compiles; Core types exist as stubs (contract 01), the app shell has both
> screens, and the specification §9 tests are written and skipped until their task lands.
> See the [team plan](public/docs/plan/README.md).

## Quick start

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/Expr.App
dotnet test ExpressionCalculator.slnx
```

## The grammar

```
E → E + T | E - T | T
T → T * F | T / F | F
F → ( E ) | n | - F | ( E ) ^ F | n ^ F
```

The last three `F` alternatives are the bonus: unary minus and a right-associative `^` (`2 ^ 3 ^ 2 = 512`).
Numbers may have decimals (`3.5`).

The parser is recursive-descent with one method per nonterminal. Left recursion is rewritten as a loop, but
the tree it builds still follows the grammar above, so `8 - 3 - 2` groups as `(8 - 3) - 2`.

## Architecture

```
src/
├─ Expr.Core/    lexer, parser, evaluator, derivation, AST, layout, ambiguity (no UI)
└─ Expr.App/     the Avalonia app (MVVM with CommunityToolkit.Mvvm)
tests/
└─ Expr.Tests/   xUnit + Shouldly
public/docs/
├─ constitution.md   project rules
└─ plan/             team plan and contracts
```

`Expr.Core` has no UI dependency:

```csharp
var analysis = new ExpressionAnalyzer().Analyze("2 + 3 * 4");
analysis.Evaluation?.Value;   // 14
analysis.Error?.Message;      // Romanian message when the input is invalid
```

## Language

Code, comments, commits and docs are in English. The interface and error messages are in Romanian.

## Contributing

Before opening a pull request:

```bash
dotnet build ExpressionCalculator.slnx
dotnet test ExpressionCalculator.slnx
dotnet format ExpressionCalculator.slnx --verify-no-changes
```

## Team

| Member | Contribution |
|---|---|
| A | Core engine: lexer, parser, evaluator, errors |
| B | Tree algorithms: derivation, AST, layout, ambiguity |
| C | Interface: both screens, tree drawing, animations |
