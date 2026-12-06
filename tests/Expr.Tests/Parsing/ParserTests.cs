namespace Expr.Tests.Parsing;

using Expr.Core.Lexing;
using Expr.Core.Parsing;
using Expr.Tests.Fixtures;
using Shouldly;

/// <summary>The parser must build exactly the hand-made fixtures. Owner: A.</summary>
public class ParserTests
{
    [Fact(Skip = Pending.A02)]
    public void TwoPlusThreeTimesFour_MatchesTheFixture()
    {
        var tree = new Parser().Parse(new Lexer().Tokenize("2 + 3 * 4"));

        Shape(tree).ShouldBe(Shape(SampleTrees.TwoPlusThreeTimesFour()));
    }

    [Fact(Skip = Pending.A02)]
    public void ParenthesizedSum_MatchesTheFixture()
    {
        var tree = new Parser().Parse(new Lexer().Tokenize("(2 + 3) * 4"));

        Shape(tree).ShouldBe(Shape(SampleTrees.ParenthesizedSumTimesFour()));
    }

    [Fact(Skip = Pending.A02)]
    public void Subtraction_GroupsToTheLeft()
    {
        // 8 - 3 - 2 = (8 - 3) - 2: the root's left child is itself a subtraction.
        var tree = new Parser().Parse(new Lexer().Tokenize("8 - 3 - 2"));

        tree.Children[1].Label.ShouldBe("-");
        tree.Children[0].Children.Count.ShouldBe(3);
    }

    /// <summary>A bracketed text form, e.g. E(T(F(2)) + ...), to compare trees structurally.</summary>
    private static string Shape(ParseNode node) =>
        node.IsTerminal ? node.Label : $"{node.Symbol}({string.Join(" ", node.Children.Select(Shape))})";
}
