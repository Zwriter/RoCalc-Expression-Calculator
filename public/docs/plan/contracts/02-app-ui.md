# Contract 2: the app (`Expr.App`)

**Implemented by:** C. **Used by:** everyone (demos, report screenshots).

## 1. Structure

- `MainWindow` with two tabs: **Calculator didactic** (`ExplorerView` / `ExplorerViewModel`) and
  **Calculator de buzunar** (`PocketCalculatorView` / `PocketCalculatorViewModel`).
- Both view models receive the same `ExpressionAnalyzer`, created in `App.OnFrameworkInitializationCompleted`.
- MVVM with `CommunityToolkit.Mvvm`; code-behind only in `ParseTreeCanvas`.

## 2. Text

- Every visible string is Romanian and lives in `.axaml` or a view model.
- Error text is always `ParseError.Message`, shown as is. Never rebuild error text in the UI.
- Token kind names in the token panel: `TokenNames.Of(kind)` (NUMĂR, PLUS, …, SFÂRȘIT, from LX-02).

## 3. `ParseTreeCanvas`

- Property `Root : ITreeNode?` (derivation tree or AST). Positions from `TreeLayout.Compute(Root)`.
- Planned properties (add when implementing C-05 / C-07): `VisibleNodes` (step by step), `Values`
  (`IReadOnlyDictionary<ParseNode, decimal>` to write values next to nodes), `CurrentNode` (highlight).
- Nonterminals: filled circle. Terminals: outlined box. Not by color alone.
- Readable without overlaps up to 10 operators (§5); scroll or zoom when wider than the panel.

## 4. Brushes (Themes/Styles.axaml)

`Brush.Nonterminal`, `Brush.Terminal`, `Brush.NodeCurrent`, `Brush.NodeValue`, `Brush.ErrorMark`, `Brush.TreeEdge`,
each with a light and a dark value. All other colors, sizes and spacing come from `Themes/Tokens.axaml`.

## 5. Errors in the UI

- Show `ParseError.Message` under the input, plus a ^ under the character at `Position` (SN-02).
- When `Position` is the End position, put the ^ just after the last character.
- The pocket calculator shows the same message on its display (§4).
