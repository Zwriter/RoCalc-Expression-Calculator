namespace Expr.Core.Evaluation;

using Expr.Core.Parsing;

/// <summary>The value of the whole tree plus the value of every node that has one.</summary>
/// <param name="Value">The value of the root.</param>
/// <param name="NodeValues">
/// Every nonterminal and every "n" leaf → its value. Operator and parenthesis leaves have no entry.
/// Keys are compared by reference.
/// </param>
/// <param name="Order">
/// The nodes of <paramref name="NodeValues"/> in postorder (children before parent): the order in which
/// the evaluation animation (EV-03) reveals values.
/// </param>
public sealed record EvalResult(
    decimal Value,
    IReadOnlyDictionary<ParseNode, decimal> NodeValues,
    IReadOnlyList<ParseNode> Order);
