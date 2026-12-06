# Tasks for C: User interface

**Owns:** `src/Expr.App/` (the whole Avalonia app).
**Implements:** [contract 02](../contracts/02-app-ui.md). **Uses:** the public types of
[contract 01](../contracts/01-core-api.md). Reach Core **only** through `ExpressionAnalyzer` and those types.
**Until A-02 / A-03 land:** the view models catch `NotImplementedException` and show a placeholder. Keep that
catch until A-03 is merged, then remove it in C-05. To try screens with data before then, pass fakes to the
3-argument `ExpressionAnalyzer(ILexer, IParser, IEvaluator)` constructor on a local branch, or set the
previewer's `Design.DataContext`. Do not merge fakes into the app's composition in `App.axaml.cs`.

## Before every pull request

- [ ] `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes` on `ExpressionCalculator.slnx`
- [ ] MVVM: logic in view models (`CommunityToolkit.Mvvm`). Code-behind only in `ParseTreeCanvas`, for drawing and the mouse.
- [ ] All visible text is Romanian and lives in `.axaml` or a view model. Error text is always
      `ParseError.Message`, shown as is.
- [ ] Only semantic tokens from `Themes/Tokens.axaml` and the tree brushes from `Themes/Styles.axaml`.
      No hardcoded colors, font sizes, radii or shadows.
- [ ] Nonterminals and terminals differ by **shape**, not only by color.
- [ ] Checked at the **minimum window size, 800 × 520**, in both the light and the dark theme. Keyboard works.
- [ ] Every C# file is at most 250 lines of code. Split views into user controls when they grow.
- [ ] Reviewed by A or B. Committed under your own name.

---

## C-01 Shell · done

`MainWindow`, two tabs (**Calculator didactic**, **Calculator de buzunar**), theme, and one shared
`ExpressionAnalyzer` composed in `App.OnFrameworkInitializationCompleted`. The only thing left: check that it
still works at 800 × 520.

---

## C-02 Input, tokens and errors · week 1 · branch `c/c-02-input`

**Requirements:** LX-01, LX-04, SN-02 · **Files:** `ExplorerView.axaml`, `ExplorerViewModel.cs` · **Depends on:** fakes until A-01

- **Token panel (LX-04).** Show one row per token: kind (`TokenNames.Of`), text and position. Show the tokens
  even when parsing fails, because `analysis.Tokens` is kept. Consider a small row view model or a grid with
  columns instead of formatted strings.
- **Error (SN-02).** Show `ParseError.Message` under the input, and a `^` under the character at `Position`,
  in the mono font so they line up. When `Position` is the End position, the `^` goes just after the last
  character (contract 02 §5). With no position (`EmptyInput`), show no caret. Use `Brush.ErrorMark`.
- Keyboard: Enter analyzes (already wired up). The focus stays in the input.

**Done when:** every `SpecCases.Invalid` input shows the right message with the caret at the right place, and the
token panel fills for valid input.

---

## C-03 ParseTreeCanvas · week 2 · branch `c/c-03-canvas`

**Requirement:** SN-03 · **File:** `Controls/ParseTreeCanvas.cs` · **Depends on:** B-03 (`TreeLayout`). Until A-02,
use trees from fakes.

- Get positions from `TreeLayout.Compute(Root)`. Pixel position = `X × horizontal spacing`,
  `Depth × vertical spacing`. Take the spacings from tokens, not literals.
- Nonterminals are **filled circles** (`Brush.Nonterminal`). Terminals are **outlined boxes** (`Brush.Terminal`).
  Edges use `Brush.TreeEdge`. Look up brushes with `ThemeBrush.Find`.
- Labels: font family and size from tokens. The placeholder's hardcoded `14` must go.
- Override `MeasureOverride` so the canvas asks for the tree's real size. Wrap it in a `ScrollViewer` (or add
  zoom) so wide trees scroll instead of being clipped.
- Redraw when the theme changes (`ActualThemeVariant`).

**Done when:** `2 + 3 * 4` and `(2 + 3) * 4` are drawn correctly (milestone M2), and a 10-operator expression
has no overlaps at 800 × 520.

---

## C-04 Derivation table · week 2 · branch `c/c-04-derivation-table`

**Requirement:** SN-04 · **Depends on:** B-01 (`DerivationBuilder`)

- Build the rows from `DerivationBuilder.Build(tree)`. Each row shows: number, sentential form (the nodes'
  `Label`s joined by spaces), and rule.
- Highlight the symbol at `ExpandedIndex` with **bold or an underline, plus color**, not color alone.
  The last row has no highlight.
- Put the table in its own user control (for example `Views/DerivationTableView.axaml`) so that
  `ExplorerView` stays small. It must fit and scroll at 800 × 520.

**Done when:** `2 + 3 * 4` shows the 9 rows of the specification, with the right symbol highlighted on each row.

---

## C-05 Step by step and evaluation animation · week 3 · branch `c/c-05-steps`

**Requirements:** SN-05, EV-03 · **Depends on:** A-02, A-03, B-01 merged (switch to the real Core in this task)

- **Remove the `NotImplementedException` catches** from both view models.
- Add the planned canvas properties (contract 02 §3): `VisibleNodes`, `Values`
  (`IReadOnlyDictionary<ParseNode, decimal>`) and `CurrentNode`.
- **Step by step (SN-05):** buttons with keyboard shortcuts for Next, Previous, Start and End. After step `k`,
  the visible nodes are the root plus the children of `Expanded` from steps 1…k. `CurrentNode` is the node
  expanded in step `k`, and the same row is highlighted in the table.
- **Evaluation (EV-03):** reveal values bottom-up in the order of `EvalResult.Order`, one node per tick. Draw
  them next to the nodes with `Brush.NodeValue`. Drive the timer from the view model, not code-behind.
  Allow skipping straight to the end.
- A new analysis or new input cancels any running animation. The UI never blocks.

**Done when:** the specification §9 valid and invalid examples can be demoed step by step (week 3 milestone).

---

## C-06 AST toggle and ambiguous mode · week 4 · branch `c/c-06-ast-ambiguous` (with B, task B-05)

**Requirements:** SN-06, AM-01 · **Depends on:** B-02, B-04

- **AST toggle:** switch the canvas `Root` between the derivation tree and `AstBuilder.Build(tree)`. For AST
  values, read `NodeValues[astNode.Source]`.
- **Ambiguous mode:** take the tokens from `analyzer.Analyze(text).Tokens`. They exist even when parsing fails.
  Pass them to `AmbiguityEnumerator.Enumerate`, and show its `ParseError.Message` if it throws. Show each
  `AmbiguousTree` (a list or a pager), with a small canvas, its value, and its error when `Error` is set.
- An `AmbiguousTree` carries only an `ErrorKind`, not a message. Get the text from
  `ErrorMessages.Format(kind, null, null, null)`, never write it yourself. Confirm this approach with A.

**Done when:** `2 + 3 * 4` shows 2 trees (14, 20), `1 + 2 + 3 + 4` shows 5, and the refusal messages appear
(week 4 milestone).

---

## C-07 Pocket calculator · week 5 · branch `c/c-07-pocket`

**Requirement:** specification §4 · **Files:** `PocketCalculatorView.axaml`, `PocketCalculatorViewModel.cs`

- Keys and history are already scaffolded. Add input from the physical keyboard: digits, operators,
  Backspace, Esc for C, and Enter.
- Errors on the display: show the same `ParseError.Message` with a caret under the position (reuse the
  approach from C-02, as a shared control if possible).
- **"Arată cum am calculat":** open a panel or dialog with a `ParseTreeCanvas`. Set `Root` to the last tree and
  `Values` to its `NodeValues` so the values appear next to the nodes. Keep the last `EvalResult`, not only
  the tree.
- Result formatting: agree with the team on the decimal separator (`.` or `,`) and on how to display long
  quotients such as `1 / 3`.

**Done when:** a full calculation works with the mouse alone and with the keyboard alone, errors are marked,
and the explanation tree shows the values.

---

## C-08 Bonus: export the tree · after C-07 · branch `c/c-08-export`

**Requirement:** BX-04. Export the current tree as PNG (`RenderTargetBitmap`) and/or SVG. Pick the file through
`StorageProvider`, behind a small interface so the view model stays testable. The export must look like the
screen and work in both themes.

---

## Week 5: screenshots

Provide screenshots of every screen for the report and the README (light and dark, at a normal size), and
help with the final demo.
