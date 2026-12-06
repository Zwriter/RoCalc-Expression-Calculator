# Tasks for B: Tree algorithms

**Owns:** `src/Expr.Core/Derivation/`, `Ast/`, `Layout/`, `Ambiguity/`, and `tests/Expr.Tests/Derivation/`,
`Layout/`, `Ambiguity/`.
**Implements:** [contract 01](../contracts/01-core-api.md), sections 5, 7 and 8.
**Until A-02 is merged (end of week 2):** work only with `tests/Expr.Tests/Fixtures/SampleTrees.cs`. If you need
another tree, add a hand-built one there. `Fixtures/` is shared, so mention the addition in your PR.
**Backup role:** if A-02 slips, help A with the parser. You know `ParseNode` best.

## Before every pull request

- [ ] `dotnet build ExpressionCalculator.slnx`
- [ ] `dotnet test ExpressionCalculator.slnx` (with this task's `Skip = Pending.Bxx` removed)
- [ ] `dotnet format ExpressionCalculator.slnx --verify-no-changes`
- [ ] Every production file is at most 250 lines of code. No Romanian text (error texts belong only in A's `ErrorMessages.cs`).
- [ ] Dictionaries keyed by tree nodes use `ReferenceEqualityComparer.Instance`. Two `2` leaves in `2 * 2` are different nodes.
- [ ] Reviewed by A or C. Committed under your own name.

---

## B-01 DerivationBuilder · week 1 · branch `b/b-01-derivation`

**Requirements:** SN-04 (data), SN-05 (data) · **File:** `Derivation/DerivationBuilder.cs` · **Depends on:** fixtures only

`Build(root)` computes the **leftmost derivation** of a finished tree (specification §6.2):

1. Start with `form = [root]`.
2. While `form` contains a nonterminal, take the leftmost one at index `i` and add the row
   `DerivationStep(number, form copy, i, node, RuleText(node))`. Then replace `form[i]` with `node.Children`.
3. Add a last row that holds only terminals: `ExpandedIndex = -1`, `Expanded = null`, `Rule = ""`.

`Number` is 1-based. You get one row per nonterminal, in preorder. For `2 + 3 * 4` that makes 9 rows.

`RuleText(node)` returns `"<Symbol> → <child Symbols separated by spaces>"`. It uses `Symbol`, not `Label`,
so a number leaf gives `n`. The one exception is a node whose only child is an `n` leaf: it gives
`"F → n (<digits>)"`. Examples: `"E → E + T"`, `"T → F"`, `"F → ( E )"`, `"F → n (2)"`.

**Tests:** remove `Skip` from `DerivationBuilderTests`. Add a test with `ParenthesizedSumTimesFour()` and
check that its rules include `"F → ( E )"`. Check also that `SententialForm` holds the tree's own node instances.

**Done when:** the 9 rows and the rule texts from the specification match.

---

## B-02 AstBuilder · week 2 · branch `b/b-02-ast`

**Requirement:** SN-06 (data) · **File:** `Ast/AstBuilder.cs` · **Depends on:** fixtures only

Collapse a derivation tree by looking at the **shape** of each node, the same way A's evaluator does:

| Shape | AST |
|---|---|
| `n` leaf | `new AstNode(digits, source: the leaf, [])` |
| one child | `Build(child)`: chains like `E → T → F → n` collapse |
| `["(", inner, ")"]` | `Build(inner)`: parentheses disappear |
| `[left, op, right]` | `new AstNode(op.Label, source: this node, [Build(left), Build(right)])` |

`Source` must be exactly the node that holds the value in `EvalResult.NodeValues`. For a number that is the
`n` leaf. For an operator it is the `[left, op, right]` node. C uses it to write values next to AST nodes.

**Tests:** remove `Skip` from `AstBuilderTests`. Add a test that `Source` points at the right nodes, and
one with an ambiguous-shaped tree (`E(E(n) + E(n))`).

**Done when:** `+(2 *(3 4))` and `*(+(2 3) 4)` match.

---

## B-03 TreeLayout · week 1 · branch `b/b-03-layout`

**Requirements:** SN-03, specification §5 "Claritate" · **File:** `Layout/TreeLayout.cs` · **Depends on:** fixtures only

`Compute(ITreeNode root)` (contract 01 §8):

- Visit the leaves from left to right and give them `X = 0, 1, 2, …`.
- Place each parent at `X = (first child's X + last child's X) / 2`.
- `Depth` is the distance from the root. The root has depth 0.
- `LeafCount` is the number of leaves. `TreeLayout.Depth` is the depth of the deepest node.
- The units are abstract. C scales them to pixels.

It works on `ITreeNode`, so the same code lays out both the derivation tree and the AST.

**Tests:** remove `Skip` from `TreeLayoutTests`. Add:
- an AST layout
- a single-number tree (`42`)
- a **no-overlap test up to 10 operators**: build or parse an expression with 10 operators and check that
  no two nodes at the same depth are closer than 1 slot. Until A-02 lands, build the tree by hand.

**Done when:** leaves are consecutive, parents are centered, and nodes do not overlap up to 10 operators.

---

## B-04 AmbiguityEnumerator · weeks 2–3 · branch `b/b-04-ambiguity`

**Requirement:** AM-01 · **Files:** `Ambiguity/AmbiguityEnumerator.cs` · **Depends on:** the enumeration needs
nothing and can start on day 1 with hand-written token lists. Un-skipping `AmbiguitySpecTests` needs A-01 (the
tests call `Lexer`) and A-03 (the values).

`Enumerate(tokens)` (contract 01 §7). The grammar is `E → E + E | E - E | E * E | E / E | n`.

1. **Validate first**, in this order:
   - Any `(` or `)` throws `ParenthesesNotAllowed` at the first parenthesis.
   - More than `MaxOperators` (4) operators throws `TooManyOperators`, with a null position.
   - The input must have the form `n (op n)* End`. Otherwise throw `ExpectedOperand` or `ExpectedOperator`
     with the same positions as A's parser.
2. **Enumerate** recursively over number ranges `[i..j]`. Take each operator `k` in the range **from left to
   right** as the root. Combine every tree of the left part with every tree of the right part. A single number
   becomes `E(n)`. An operator node is `E(left, op, right)`. Every node is `"E"` or a terminal.
3. Build **new nodes for every tree**. Do not share subtrees between trees. The UI draws and evaluates each
   tree on its own, and nodes are compared by reference.
4. Evaluate each tree with A's `Evaluator`. If it throws `ParseError` (for example on division by zero), the
   tree gets `Value = null` and `Error = kind`.

The number of trees is a Catalan number: 1 operator gives 1, 2 give 2, 3 give 5, 4 give 14.

**Tests:** remove `Skip` from `AmbiguitySpecTests`. Add tests for:
- the stable order (the first tree's root is the leftmost operator)
- 14 trees for 4 operators
- a tree with division by zero (`1 / 0 + 1`) that gets an `Error` while the other trees get values

**Done when:** every `SpecCases.Ambiguous` row passes, and both refusal tests pass.

---

## B-05 Ambiguous-mode screen with C · week 4 · C's branch

**Requirement:** AM-01 (UI). Pair with C on C-06. C owns `src/Expr.App/`, so your changes go through C's PR.
Help with:
- turning `AmbiguousTree` into the view model
- showing each tree with its value, or its error
- explaining the ambiguity in the UI text (in Romanian)

---

## Week 5: report

Write the report chapter that compares the hand derivations from week 1 with the app's derivation table and
tree. Include screenshots from C.
