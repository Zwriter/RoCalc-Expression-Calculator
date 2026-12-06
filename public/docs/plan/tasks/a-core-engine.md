# Tasks for A: Core engine

**Owns:** `src/Expr.Core/Lexing/`, `Parsing/`, `Evaluation/`, `Errors/`, `ExpressionAnalyzer.cs`,
`ExpressionAnalysis.cs`, `ExpressionCalculator.slnx`, and the matching folders under `tests/Expr.Tests/`.
**Implements:** [contract 01](../contracts/01-core-api.md), sections 1–4 and 6.
**Critical path:** A-02 must be in `main` by the **end of week 2**. B and C stop using fixtures after that.

## Before every pull request

- [ ] `dotnet build ExpressionCalculator.slnx`
- [ ] `dotnet test ExpressionCalculator.slnx` (with this task's `Skip = Pending.Axx` removed)
- [ ] `dotnet format ExpressionCalculator.slnx --verify-no-changes`
- [ ] Every production file is at most 250 lines of code. No Romanian text outside `ErrorMessages.cs`.
- [ ] Bad input raises only `ParseError`. Any other exception is a bug.
- [ ] New tests check `ErrorKind` and `Position`, never the message text. Only `ErrorMessagesTests` checks text.
- [ ] Reviewed by B or C. Committed under your own name.

---

## A-01 Lexer · week 1 · branch `a/a-01-lexer`

**Requirements:** LX-01, LX-02, LX-03 · **File:** `Lexing/Lexer.cs` · **Depends on:** nothing

Implement `Lexer.Tokenize(string text)` so that it follows contract 01 §2:

- Skip whitespace. Map `+ - * / ( )` to `Plus, Minus, Star, Slash, LParen, RParen`.
- `Number` is one or more digits. Parse it with `decimal.TryParse(..., CultureInfo.InvariantCulture)`. If it
  does not fit, throw `ParseError(Overflow, position of the number)`.
- Positions are **1-based** and point at the token's first character.
- The list always ends with exactly one `End` token, with `Text = ""` and `Position = text.Length + 1`.
- Empty or whitespace-only text throws `ParseError(EmptyInput)` with a null position.
- Any other character throws `ParseError(UnknownCharacter, position, found: that character)`.

**Tests:** remove `Skip` from `LexerTests`. Add tests for:
- `""` and `"   "` giving `EmptyInput`
- each operator and parenthesis kind
- the `End` position when the input has trailing spaces (`"2 "` gives End at 3)
- multi-digit numbers next to operators with no spaces (`"12+3"`)

**Done when:** `LexerTests` passes and the `UnknownCharacter`, `Overflow` and `EmptyInput` cases are covered.

---

## A-02 Parser · week 2 (hard deadline) · branch `a/a-02-parser`

**Requirements:** SN-01, SN-02 · **File:** `Parsing/Parser.cs` · **Depends on:** A-01 (only for the tests)

Write a recursive-descent parser with one private method per nonterminal: `ParseE`, `ParseT`, `ParseF`.

- `E → T { (+|-) T }` and `T → F { (*|/) F }` are **while loops**. Each new operator wraps the tree built
  so far as the **left child** of a new node (specification §6.2):
  `left = ParseNode.Nonterminal("E", left, op, ParseT())`. This makes `8 - 3 - 2` give `E(E(E(T) - T) - T)`.
- A lone `T` still gets its own node: `E(T)`, `T(F)`, `F(n)`. The tree must have the same shape as
  `SampleTrees.TwoPlusThreeTimesFour()` and `ParenthesizedSumTimesFour()`.
- Create nodes only with `ParseNode.Nonterminal` and `ParseNode.Terminal`. Use `GrammarSymbols` for symbol names.
- Look ahead by one token only.

Errors (contract 01 §6; the expected positions are in `SpecCases.Invalid`):

| Situation | Error |
|---|---|
| A number or `(` was expected but the input ended (`"2 +"`) | `ExpectedOperand`, position = End position, `found` = null |
| A number or `(` was expected but another token came (`") 2"`) | `ExpectedOperand`, that token's position, `found` = its text |
| After a full `E`, the next token is not `End` (`"2 3"`, `"2 )"`) | `ExpectedOperator`, that token's position and text |
| A `(` was never closed (`"(2 + 3"`) | `MissingClosingParen`, position = End position, `relatedPosition` = position of the `(` |

**Tests:** remove `Skip` from `ParserTests`. Add one test per row of the table above, and one for `"((7))"`.

**Done when:** both fixtures match, `8 - 3 - 2` groups to the left, and every error has the right kind and position.
Tell B and C in the team chat as soon as it is merged.

> **Open question for the team: very deep input.** Thousands of `(` (or a very long `1+1+…`) make the
> recursion (parser, evaluator, B's builders, layout) deep enough to overflow the stack. A stack overflow
> crashes the app, and the constitution says it must not freeze on any input. Propose a limit, for example
> a maximum nesting depth with a new `ErrorKind`. That is a contract change: open a PR that updates
> contract 01 §6 and `ErrorMessages`, and get both B and C to approve it.

---

## A-03 Evaluator · week 2 · branch `a/a-03-evaluator`

**Requirements:** EV-01, EV-02 · **File:** `Evaluation/Evaluator.cs` · **Depends on:** A-01 and A-02 (only for `EvaluationSpecTests`)

Implement `Evaluate(ParseNode root)` as a postorder walk that **looks only at the shape of each node**
(contract 01 §4), never at symbol names. B's ambiguous trees (`E(E + E)`) must work too.

| Shape | Value |
|---|---|
| `n` leaf | `decimal.Parse(token.Text, CultureInfo.InvariantCulture)` |
| one child | the child's value |
| `[left, op leaf, right]` | `left op right` |
| `["(", inner, ")"]` | the value of `inner` |

- `NodeValues` holds every nonterminal and every `n` leaf. Operator and parenthesis leaves are not in it.
  Use `ReferenceEqualityComparer.Instance`.
- `Order` lists the same nodes in postorder (children before their parent). The root is last.
- Division by zero throws `ParseError(DivisionByZero, position of the "/" token)`.
- Catch `OverflowException` from `decimal` arithmetic and throw `ParseError(Overflow)` instead.
  The position is null for intermediate results.

**Tests:** remove `Skip` from `EvaluationSpecTests`. Add tests for:
- an ambiguous-shaped tree built by hand (`E(E(n) * E(n))`)
- `Order` being in postorder
- `NodeValues` leaving out operator and parenthesis leaves
- overflow, for example `79228162514264337593543950335 + 1`

**Done when:** every `SpecCases.Valid` and `SpecCases.Invalid` row passes through `ExpressionAnalyzer`. Tell C,
who will then remove the temporary `NotImplementedException` catch from the view models.

---

## A-04 Coverage gate · week 3 · branch `a/a-04-coverage`

**Requirement:** specification §5 "Testare" · **Depends on:** A-01…A-03 merged

- Bring line coverage of `Expr.Core` to at least 70% (constitution: required from M2 on). Run
  `dotnet test --settings tests/Expr.Tests/coverage.runsettings` to measure it.
- In `.github/workflows/ci.yaml`, remove `continue-on-error: true` and the `TODO(M2)` comment from the
  "Check Expr.Core coverage" step.
- Add `ExpressionAnalyzer` tests that use the real lexer, parser and evaluator. Check that the tokens are kept
  when parsing fails (contract 01 §6).
- Polish errors: check every row of contract 01 §6 end to end, and fix any position that does not match.

**Done when:** CI fails if coverage drops below 70%, and passes on `main`.

---

## A-05 Bonus: unary minus, decimals, power · week 4 · branch `a/a-05-bonus`

**Requirements:** BX-01, BX-02 · **This is a contract change.** First open a PR that updates contract 01
(grammar §1, tokens §2, shapes §4) and get both B and C to approve it. Then implement.

- BX-01: decimals such as `3.5`, using `.` with the invariant culture. Unary minus such as `-2` or `-(1+2)`.
  This needs a new evaluator shape, `[op, operand]`.
- BX-02: `^`, right-associative and binding tighter than `*` and `/`: `2 ^ 3 ^ 2 = 512`.
  Right-associative means the right operand is parsed recursively, not with a loop.
- Coordinate with the other members. B: `RuleText` and AST handling of the new shapes. C: a `TokenNames`
  entry for the new token kind, and pocket-calculator keys if wanted.

**Done when:** the new cases are in `SpecCases`, and all existing tests still pass.

---

## Week 5: report

Write the report chapter on the grammar, and on how left recursion was rewritten as a loop while still
building the left-recursive tree. Include the hand derivations from week 1.
