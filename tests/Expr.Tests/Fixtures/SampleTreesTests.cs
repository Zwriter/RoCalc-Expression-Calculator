namespace Expr.Tests.Fixtures;

using Expr.Core.Lexing;
using Expr.Core.Parsing;
using Shouldly;

public class SampleTreesTests
{
    [Fact]
    public void TwoPlusThreeTimesFour_HasTheLeavesOfTheInput()
    {
        var leaves = SampleTrees.Leaves(SampleTrees.TwoPlusThreeTimesFour()).Select(n => n.Label);

        string.Join(" ", leaves).ShouldBe("2 + 3 * 4");
    }

    [Fact]
    public void ParenthesizedSumTimesFour_HasTheLeavesOfTheInput()
    {
        var leaves = SampleTrees.Leaves(SampleTrees.ParenthesizedSumTimesFour()).Select(n => n.Label);

        string.Join(" ", leaves).ShouldBe("( 2 + 3 ) * 4");
    }

    [Fact]
    public void NumberLeaf_UsesSymbolNButShowsItsDigits()
    {
        var leaf = ParseNode.Terminal(new Token(TokenKind.Number, "42", 1));

        leaf.Symbol.ShouldBe(GrammarSymbols.Number);
        leaf.Label.ShouldBe("42");
        leaf.IsTerminal.ShouldBeTrue();
    }

    [Fact]
    public void Nonterminal_WithoutChildren_IsRejected()
    {
        Should.Throw<ArgumentException>(() => ParseNode.Nonterminal(GrammarSymbols.Factor));
    }

    [Fact]
    public void EqualLookingNodes_AreDistinct()
    {
        var a = ParseNode.Terminal(new Token(TokenKind.Number, "2", 1));
        var b = ParseNode.Terminal(new Token(TokenKind.Number, "2", 1));

        a.Equals(b).ShouldBeFalse();
    }
}
