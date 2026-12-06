namespace Expr.Core.Trees;

/// <summary>
/// A node that can be laid out and drawn. Implemented by <see cref="Parsing.ParseNode"/> (derivation tree)
/// and <see cref="Ast.AstNode"/> (abstract syntax tree), so one layout and one canvas serve both.
/// </summary>
public interface ITreeNode
{
    /// <summary>The text drawn inside the node, for example "E", "+" or "12".</summary>
    string Label { get; }

    /// <summary>True for leaves that come from a token (terminals); false for nonterminals.</summary>
    bool IsTerminal { get; }

    IReadOnlyList<ITreeNode> Children { get; }
}
