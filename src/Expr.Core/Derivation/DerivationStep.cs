namespace Expr.Core.Derivation;

using Expr.Core.Parsing;

/// <summary>One row of the leftmost-derivation table (SN-04) and one step of the step-by-step view (SN-05).</summary>
/// <param name="Number">1-based row number.</param>
/// <param name="SententialForm">
/// The sentential form as tree nodes, left to right: nonterminals not yet expanded and terminals already reached.
/// The UI prints each node's <see cref="ParseNode.Label"/>.
/// </param>
/// <param name="ExpandedIndex">
/// Index in <paramref name="SententialForm"/> of the leftmost nonterminal replaced in this step (to highlight),
/// or -1 on the last row, which holds only terminals.
/// </param>
/// <param name="Expanded">The node replaced in this step (its children appear in the next row); null on the last row.</param>
/// <param name="Rule">The rule as text, for example "E → E + T" or "F → n (2)"; empty on the last row.</param>
public sealed record DerivationStep(
    int Number,
    IReadOnlyList<ParseNode> SententialForm,
    int ExpandedIndex,
    ParseNode? Expanded,
    string Rule);
