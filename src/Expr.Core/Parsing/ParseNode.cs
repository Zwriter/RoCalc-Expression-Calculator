namespace Expr.Core.Parsing;

using Expr.Core.Lexing;
using Expr.Core.Trees;

/// <summary>
/// A node of the derivation tree. A class on purpose, not a record: nodes are compared by reference,
/// so two equal-looking subtrees ("2" and "2" in 2 * 2) stay distinct keys in
/// <see cref="Evaluation.EvalResult.NodeValues"/>.
/// </summary>
public sealed class ParseNode : ITreeNode
{
    private ParseNode(string symbol, IReadOnlyList<ParseNode> children, Token? token)
    {
        Symbol = symbol;
        Children = children;
        Token = token;
    }

    /// <summary>"E", "T", "F" for nonterminals; "n", "+", "-", "*", "/", "(", ")" for terminals.</summary>
    public string Symbol { get; }

    public IReadOnlyList<ParseNode> Children { get; }

    /// <summary>The token of a terminal leaf; null for nonterminals.</summary>
    public Token? Token { get; }

    public bool IsTerminal => Token is not null;

    /// <summary>The number's digits for "n" leaves, otherwise the symbol.</summary>
    public string Label => Token?.Text ?? Symbol;

    IReadOnlyList<ITreeNode> ITreeNode.Children => Children;

    public static ParseNode Nonterminal(string symbol, params ParseNode[] children)
    {
        ArgumentException.ThrowIfNullOrEmpty(symbol);
        if (children.Length == 0)
        {
            throw new ArgumentException("A nonterminal needs at least one child.", nameof(children));
        }

        return new ParseNode(symbol, children, null);
    }

    public static ParseNode Terminal(Token token)
    {
        ArgumentNullException.ThrowIfNull(token);
        var symbol = token.Kind == TokenKind.Number ? GrammarSymbols.Number : token.Text;
        return new ParseNode(symbol, [], token);
    }

    public override string ToString() => Label;
}
