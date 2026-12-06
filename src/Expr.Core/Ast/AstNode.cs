namespace Expr.Core.Ast;

using Expr.Core.Parsing;
using Expr.Core.Trees;

/// <summary>
/// A node of the abstract syntax tree (SN-06): only operators and numbers.
/// <see cref="Source"/> points back to the derivation-tree node it came from, so the UI can read its value
/// from <see cref="Evaluation.EvalResult.NodeValues"/>.
/// </summary>
public sealed class AstNode : ITreeNode
{
    public AstNode(string label, ParseNode source, IReadOnlyList<AstNode> children)
    {
        Label = label;
        Source = source;
        Children = children;
    }

    /// <summary>An operator ("+", "-", "*", "/") or the digits of a number.</summary>
    public string Label { get; }

    /// <summary>
    /// For a number: the "n" leaf. For an operator: the nonterminal whose children are [left, operator, right].
    /// </summary>
    public ParseNode Source { get; }

    public IReadOnlyList<AstNode> Children { get; }

    public bool IsTerminal => Children.Count == 0;

    IReadOnlyList<ITreeNode> ITreeNode.Children => Children;

    public override string ToString() => Label;
}
