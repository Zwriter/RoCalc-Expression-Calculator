# Team plan: RoCalc / Expression Calculator

A team of 3. The goal: **everyone works in parallel from day 1**, because the points of contact (the
**contracts**) are fixed from the start and the Core stubs already compile.

> The specification says "1–2 students". Check with the teacher that 3 is fine (a bonus or two may be expected).

---

## 1. Roles

| Person | Role | Owns |
|---|---|---|
| **A** | Core engine | Lexer, Parser, Evaluator, `ErrorKind` / `ParseError` / `ErrorMessages`, `ExpressionAnalyzer` |
| **B** | Tree algorithms | DerivationBuilder, AstBuilder, TreeLayout, AmbiguityEnumerator |
| **C** | User interface | The Avalonia app: both screens, `ParseTreeCanvas`, animations, themes |

Replace A/B/C with your names.

## 2. The contracts

| Contract | File | Implemented by | Used by |
|---|---|---|---|
| Core API | [contracts/01-core-api.md](contracts/01-core-api.md) | A (sections 1–4, 6), B (sections 5, 7, 8) | everyone |
| The app UI | [contracts/02-app-ui.md](contracts/02-app-ui.md) | C | everyone |

**Day 0 is already done:** every public type from contract 01 exists in `Expr.Core` with
`throw new NotImplementedException()` bodies, so B and C can call Core right away. Until A-02 is merged, B and
C use the hand-built trees in `tests/Expr.Tests/Fixtures/SampleTrees.cs`.

## 3. Who owns which folders

```
ExpressionCalculator.slnx                          A
src/Expr.Core/
├─ Lexing/  Parsing/  Evaluation/  Errors/         A
├─ ExpressionAnalyzer.cs, ExpressionAnalysis.cs    A
├─ Derivation/  Ast/  Layout/  Ambiguity/          B
└─ Trees/ITreeNode.cs                              contract (PR with 2 approvals)
src/Expr.App/                                      C
tests/Expr.Tests/
├─ Lexing/  Parsing/  Evaluation/  Errors/         A
├─ Derivation/  Layout/  Ambiguity/                B
├─ Fixtures/  SpecCases.cs  Pending.cs             everyone
public/docs/plan/contracts/                        everyone (PR with 2 approvals)
```

## 4. Tasks

Requirement IDs refer to the specification. A task is done when its tests pass with the `Skip` removed.
The detailed task files are in [tasks/](tasks/): [A](tasks/a-core-engine.md) · [B](tasks/b-tree-algorithms.md) ·
[C](tasks/c-user-interface.md).

### A: Core engine
| Task | Requirements | What |
|---|---|---|
| **A-01** Lexer | LX-01, LX-02, LX-03 | Tokens with 1-based positions, `End` token, unknown character, empty input, overflow. Un-skip `LexerTests`. |
| **A-02** Parser | SN-01, SN-02 | `ParseE` / `ParseT` / `ParseF`, while loops that build the tree **to the left** (§6.2). All three error kinds with positions. Un-skip `ParserTests`. **Due end of week 2** — B and C switch from fixtures to it. |
| **A-03** Evaluator | EV-01, EV-02 | Postorder, `NodeValues` + `Order`, division by zero, overflow. Works on any tree shape (contract 01 §4). Un-skip `EvaluationSpecTests`. |
| **A-04** Coverage | §5 Testare | Core ≥ 70%; remove `continue-on-error` from CI. |
| **A-05** Bonus | BX-01, BX-02 | Unary minus and decimals; `^` right-associative (2 ^ 3 ^ 2 = 512). Grammar change = contract change. |

### B: Tree algorithms
| Task | Requirements | What |
|---|---|---|
| **B-01** DerivationBuilder | SN-04 (data), SN-05 (data) | Preorder replacement, rule texts. Un-skip `DerivationBuilderTests`. |
| **B-02** AstBuilder | SN-06 (data) | Collapse chains, drop parentheses. Un-skip `AstBuilderTests`. |
| **B-03** TreeLayout | SN-03, §5 Claritate | Leaves in consecutive slots, parents centered. No overlaps up to 10 operators. Un-skip `TreeLayoutTests`. |
| **B-04** AmbiguityEnumerator | AM-01 | All trees for ≤ 4 operators, each evaluated with A's evaluator. Un-skip `AmbiguitySpecTests`. Can start day 1 with hand-written token lists. |
| **B-05** Help C | AM-01 (UI) | Pair with C on the ambiguous-mode screen. |

### C: User interface
| Task | Requirements | What |
|---|---|---|
| **C-01** Shell | — | Window, two tabs, theme. *(Scaffold done.)* |
| **C-02** Input + tokens + errors | LX-01, LX-04, SN-02 | Token panel, error message, ^ under the bad character. |
| **C-03** ParseTreeCanvas | SN-03 | Draw with B's `TreeLayout`; nonterminals filled, terminals outlined. |
| **C-04** Derivation table | SN-04 | Table from `DerivationStep`, expanded symbol highlighted. |
| **C-05** Step by step + animation | SN-05, EV-03 | One node per step with the table row highlighted; values appear bottom-up from `EvalResult.Order`. |
| **C-06** AST toggle + ambiguous mode | SN-06, AM-01 | Switch trees; show every ambiguous tree with its value. |
| **C-07** Pocket calculator | §4 | Keys, history, error on the display, "Arată cum am calculat" with values next to nodes. |
| **C-08** Bonus | BX-04 | Export the tree as PNG/SVG. |

## 5. Schedule

| Week | A | B | C | Milestone (everyone) |
|---|---|---|---|---|
| **1** | A-01 | B-01, B-03 on fixtures | C-02 (fake data) | Hand derivations of 3 expressions (for the report) |
| **2** | A-02, A-03 | B-02, B-04 | C-03, C-04 on fixtures | **M2:** real parser in `main`; `2 + 3 * 4` and `(2 + 3) * 4` drawn |
| **3** | A-04, error polish | B-04 done | Switch to real Core; C-05 | Demo §9 valid + invalid examples |
| **4** | A-05 | B-05 | C-06 | Demo ambiguous mode |
| **5** | Report: grammar, left recursion as a loop | Report: hand derivation vs. app | C-07, screenshots | Final presentation, README, report |

The only hard dependency: **A-02 by the end of week 2.** If A falls behind, B helps (B knows `ParseNode` best).

## 6. Git

- `main` always compiles and passes the tests.
- One branch per task: `a/a-02-parser`, `b/b-03-layout`, `c/c-03-canvas`.
- Small PRs reviewed by at least one other person.
- Code, comments, commits and docs in English; UI and error messages in Romanian.
- Every commit has its real author: the README must show each person's contribution.

## 7. Done means

- [ ] It compiles and the tests pass (with this task's `Skip` removed).
- [ ] It follows the contract (names, signatures, messages).
- [ ] It does not freeze the app on bad input.
- [ ] It was reviewed and merged into `main`.
