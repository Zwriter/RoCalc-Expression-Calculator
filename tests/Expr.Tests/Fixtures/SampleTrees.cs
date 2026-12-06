namespace Expr.Tests.Fixtures;

using Expr.Core.Lexing;
using Expr.Core.Parsing;
using static Expr.Core.Parsing.GrammarSymbols;

/// <summary>
/// Derivation trees built by hand, exactly as the parser must build them. B and C use these until the
/// real parser (A-02) is merged; afterwards they stay as the expected output in parser tests.
/// </summary>
public static class SampleTrees
{
    /// <summary>2 + 3 * 4 (specification §2): E → E + T, with T → T * F under the "+".</summary>
    public static ParseNode TwoPlusThreeTimesFour()
    {
        var two = Number("2", 1);
        var plus = Op(TokenKind.Plus, "+", 3);
        var three = Number("3", 5);
        var times = Op(TokenKind.Star, "*", 7);
        var four = Number("4", 9);

        var left = ParseNode.Nonterminal(Expression, ParseNode.Nonterminal(Term, ParseNode.Nonterminal(Factor, two)));
        var product = ParseNode.Nonterminal(
            Term,
            ParseNode.Nonterminal(Term, ParseNode.Nonterminal(Factor, three)),
            times,
            ParseNode.Nonterminal(Factor, four));

        return ParseNode.Nonterminal(Expression, left, plus, product);
    }

    /// <summary>(2 + 3) * 4: the sum sits inside F → ( E ).</summary>
    public static ParseNode ParenthesizedSumTimesFour()
    {
        var open = Op(TokenKind.LParen, "(", 1);
        var two = Number("2", 2);
        var plus = Op(TokenKind.Plus, "+", 4);
        var three = Number("3", 6);
        var close = Op(TokenKind.RParen, ")", 7);
        var times = Op(TokenKind.Star, "*", 9);
        var four = Number("4", 11);

        var sum = ParseNode.Nonterminal(
            Expression,
            ParseNode.Nonterminal(Expression, ParseNode.Nonterminal(Term, ParseNode.Nonterminal(Factor, two))),
            plus,
            ParseNode.Nonterminal(Term, ParseNode.Nonterminal(Factor, three)));
        var group = ParseNode.Nonterminal(Factor, open, sum, close);
        var product = ParseNode.Nonterminal(Term, ParseNode.Nonterminal(Term, group), times, ParseNode.Nonterminal(Factor, four));

        return ParseNode.Nonterminal(Expression, product);
    }

    /// <summary>The leaves of a tree from left to right.</summary>
    public static IEnumerable<ParseNode> Leaves(ParseNode node) =>
        node.IsTerminal ? [node] : node.Children.SelectMany(Leaves);

    private static ParseNode Number(string text, int position) =>
        ParseNode.Terminal(new Token(TokenKind.Number, text, position));

    private static ParseNode Op(TokenKind kind, string text, int position) =>
        ParseNode.Terminal(new Token(kind, text, position));
}
