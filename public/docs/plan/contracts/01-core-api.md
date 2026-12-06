# Contract 1: the Core API (`Expr.Core`)

**Implemented by:** A (sections 1–4, 6), B (sections 5, 7, 8). **Used by:** C, the tests.

`Expr.Core` is a class library with no UI reference. Namespaces follow the folders: `Expr.Core.Lexing`,
`Expr.Core.Parsing`, `Expr.Core.Evaluation`, `Expr.Core.Errors`, `Expr.Core.Derivation`, `Expr.Core.Ast`,
`Expr.Core.Layout`, `Expr.Core.Ambiguity`, `Expr.Core.Trees`, and `Expr.Core` for the pipeline.
The source files hold the full signatures and XML docs; this file states the rules.

## 1. Grammar

```
E → E + T | E - T | T
T → T * F | T / F | F
F → ( E ) | n | - F | ( E ) ^ F | n ^ F
```

Implemented as `E → T { (+|-) T }`, `T → F { (*|/) F }` with while loops, but the **tree follows the
original grammar**: each new operator makes the tree built so far the left child of a new node (§6.2).
So `8 - 3 - 2` gives `E(E(E(T) - T) - T)`.

Bonus BX-01 / BX-02 (the last three `F` alternatives): unary minus and `^`. `F` is recursive on the right, so
`^` is right-associative (`2 ^ 3 ^ 2 = 2 ^ (3 ^ 2) = 512`) and binds tighter than unary minus
(`-2 ^ 2 = -4`, `2 ^ -1 = 0.5`). Expressions without these operators get exactly the same trees as before.

## 2. Lexing

- `TokenKind`: `Number, Plus, Minus, Star, Slash, Caret, LParen, RParen, End` (`Caret` = `^`, BX-02).
- `record Token(TokenKind Kind, string Text, int Position)`. **Positions are 1-based** (specification §9).
- Whitespace is skipped. The list always ends with exactly one `End` token at position `text.Length + 1`, Text `""`.
- `Number` = one or more digits, optionally followed by `.` and one or more digits (BX-01, invariant culture).
  `3.` and `.5` are not numbers: the `.` is an `UnknownCharacter`. A number that does not fit in `decimal` → `Overflow`.

## 3. Parsing

- `ParseNode` is a **class** (reference equality). Nonterminals: `Symbol` = `"E" | "T" | "F"`, `Token` = null,
  at least one child. Terminals: `Token` set, no children, `Symbol` = `"n"` for numbers, otherwise the token text.
- `Label` = token text for leaves (`"2"`, `"+"`), symbol for nonterminals.
- Build nodes only with `ParseNode.Nonterminal(symbol, children…)` and `ParseNode.Terminal(token)`.
- The parser looks at one token at a time.
- At most `Parser.MaxTokens = 500` tokens (not counting `End`), otherwise `TooLong`. This bounds the depth of
  every tree, so the recursive code (parser, evaluator, derivation, layout) cannot overflow the stack.
- The tree for `2 + 3 * 4` must equal `SampleTrees.TwoPlusThreeTimesFour()`.

## 4. Evaluation

- `record EvalResult(decimal Value, IReadOnlyDictionary<ParseNode, decimal> NodeValues, IReadOnlyList<ParseNode> Order)`.
- `NodeValues`: every nonterminal and every `n` leaf. Operator and parenthesis leaves have no entry.
- `Order`: the same nodes in postorder; the root is last.
- The evaluator looks only at **shapes**, not symbol names, so it also evaluates ambiguous-grammar trees:
  `n` leaf · one child (pass the value up) · `[left, op, right]` · `["(", inner, ")"]` ·
  `["-", operand]` (unary minus) · `["(", inner, ")", "^", right]`.
- Type `decimal`. Division by zero → `DivisionByZero` at the `/` token. Overflow → `Overflow`.
- `^` needs a whole-number exponent, otherwise `NonIntegerExponent` at the `^`. The result is exact; a negative
  exponent gives `1 / x^|n|`, so `0 ^ -1` → `DivisionByZero` at the `^`.

## 5. Derivation and AST (B)

- `DerivationBuilder.Build(root)` returns one `DerivationStep` per nonterminal, in **preorder**, plus a last row
  with only terminals (`ExpandedIndex = -1`, `Expanded = null`, `Rule = ""`).
- Rule text: `"<symbol> → <child symbols separated by spaces>"`, numbers as `"F → n (<digits>)"`.
  Example rows for `2 + 3 * 4` are in `DerivationBuilderTests`.
- `AstBuilder.Build(root)` returns `AstNode`s: operators with two children, numbers as leaves, unary minus as
  `"-"` with one child. `AstNode.Source` is the parse node whose value the UI shows (the `n` leaf, or the node
  whose children hold the operator: `[left, op, right]`, `["-", operand]`, `["(", inner, ")", "^", right]`).

## 6. Errors (A)

- One exception type: `ParseError(ErrorKind kind, int? position, string? found, int? relatedPosition)`.
- `Message` comes from `ErrorMessages.Format` and is the only place Romanian error text lives.

| Kind | Position | Message |
|---|---|---|
| `EmptyInput` | null | Introduceți o expresie |
| `UnknownCharacter` | the character | Caracter necunoscut «$» la poziția 3 |
| `ExpectedOperand` (at End, `found` = null) | End position | La sfârșitul expresiei: aștept un număr sau «(» |
| `ExpectedOperand` | the token | Poziția 1: aștept un număr sau «(», am găsit «)» |
| `ExpectedOperator` | the token | Poziția 3: aștept un operator, am găsit «3» |
| `MissingClosingParen` | End position; `relatedPosition` = the "(" | Lipsește «)» pentru paranteza deschisă la poziția 1 |
| `DivisionByZero` | the "/" | Împărțire la zero |
| `Overflow` | the number, or null | Depășire: numărul este prea mare |
| `NonIntegerExponent` | the "^" | Exponentul trebuie să fie un număr întreg |
| `TooLong` | null | Expresia este prea lungă: cel mult 500 de numere, operatori și paranteze |
| `TooManyOperators` | null | Modul ambiguu acceptă cel mult 4 operatori |
| `ParenthesesNotAllowed` | the "(" | Gramatica ambiguă nu conține paranteze |

`ExpressionAnalyzer.Analyze(text)` never throws for bad input: it returns an `ExpressionAnalysis` with every
stage reached so far filled in (tokens are kept when parsing fails, so the token panel still shows them).

## 7. Ambiguity (B)

- Grammar: `E → E + E | E - E | E * E | E / E | E ^ E | n` (the specification shows `+` and `*`; §9 also uses
  `-`; `^` comes with BX-02). Numbers may be decimals. Unary minus is not in this grammar: a leading `-` is an
  `ExpectedOperand`.
- `AmbiguityEnumerator.Enumerate(tokens)` takes lexer output of the form `n (op n)* End`, at most
  `MaxOperators = 4` operators, and returns every tree in a stable order (root operator from left to right).
- Every node is `"E"` or a terminal. Each `AmbiguousTree` holds the value from the evaluator, or `Error` when
  that tree fails (division by zero).

## 8. Layout (B)

- `ITreeNode { Label, IsTerminal, Children }` is implemented by `ParseNode` and `AstNode`.
- `TreeLayout.Compute(root)`: leaves get `X = 0, 1, 2, …` from left to right; each parent's `X` is the middle of
  its first and last child; `Depth` = distance from the root. Units are abstract; the canvas scales them.
