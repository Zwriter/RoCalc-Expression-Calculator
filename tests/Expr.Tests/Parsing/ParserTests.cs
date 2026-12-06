namespace Expr.Tests.Parsing;

using Expr.Core.Errors;
using Expr.Core.Lexing;
using Expr.Core.Parsing;
using Expr.Tests.Fixtures;
using Shouldly;

/// <summary>The parser must build exactly the hand-made fixtures. Owner: A.</summary>
public class ParserTests
{
    [Fact]
    public void TwoPlusThreeTimesFour_MatchesTheFixture()
    {
        var tree = new Parser().Parse(new Lexer().Tokenize("2 + 3 * 4"));

        Shape(tree).ShouldBe(Shape(SampleTrees.TwoPlusThreeTimesFour()));
    }

    [Fact]
    public void ParenthesizedSum_MatchesTheFixture()
    {
        var tree = new Parser().Parse(new Lexer().Tokenize("(2 + 3) * 4"));

        Shape(tree).ShouldBe(Shape(SampleTrees.ParenthesizedSumTimesFour()));
    }

    [Fact]
    public void Subtraction_GroupsToTheLeft()
    {
        // 8 - 3 - 2 = (8 - 3) - 2: the root's left child is itself a subtraction.
        var tree = new Parser().Parse(new Lexer().Tokenize("8 - 3 - 2"));

        tree.Children[1].Label.ShouldBe("-");
        tree.Children[0].Children.Count.ShouldBe(3);
    }

    [Fact]
    public void NestedParentheses_KeepEveryLevel()
    {
        Shape(Parse("((7))")).ShouldBe("E(T(F(( E(T(F(( E(T(F(7))) )))) ))))");
    }

    [Theory]
    [InlineData("2 ^ 3 ^ 2", "E(T(F(2 ^ F(3 ^ F(2)))))")]          // right-associative
    [InlineData("-2 ^ 2", "E(T(F(- F(2 ^ F(2)))))")]                // unary minus outside the power
    [InlineData("2 ^ -1", "E(T(F(2 ^ F(- F(1)))))")]
    [InlineData("(1) ^ 2", "E(T(F(( E(T(F(1))) ) ^ F(2))))")]
    [InlineData("2 - -3", "E(E(T(F(2))) - T(F(- F(3))))")]
    public void BonusOperators_FollowTheGrammar(string text, string shape)
    {
        Shape(Parse(text)).ShouldBe(shape);
    }

    [Theory]
    [InlineData("2 +", ErrorKind.ExpectedOperand, 4, null, null)]
    [InlineData(") 2", ErrorKind.ExpectedOperand, 1, ")", null)]
    [InlineData("2 * * 3", ErrorKind.ExpectedOperand, 5, "*", null)]
    [InlineData("2 3", ErrorKind.ExpectedOperator, 3, "3", null)]
    [InlineData("2 ^", ErrorKind.ExpectedOperand, 4, null, null)]
    [InlineData("-", ErrorKind.ExpectedOperand, 2, null, null)]
    [InlineData("2 )", ErrorKind.ExpectedOperator, 3, ")", null)]
    [InlineData("(2 3)", ErrorKind.ExpectedOperator, 4, "3", null)]
    [InlineData("(2 + 3", ErrorKind.MissingClosingParen, 7, null, 1)]
    [InlineData("1 + ((2)", ErrorKind.MissingClosingParen, 9, null, 5)]
    public void BadInput_ReportsKindPositionAndFound(string text, ErrorKind kind, int position, string? found, int? related)
    {
        var error = Should.Throw<ParseError>(() => Parse(text));

        error.Kind.ShouldBe(kind);
        error.Position.ShouldBe(position);
        error.Found.ShouldBe(found);
        error.RelatedPosition.ShouldBe(related);
    }

    [Fact]
    public void DeepestNestingWithinTheLimit_Parses()
    {
        var depth = (Parser.MaxTokens - 1) / 2;   // depth × "(" + "1" + depth × ")" = 499 tokens

        Parse(new string('(', depth) + "1" + new string(')', depth)).Symbol.ShouldBe("E");
    }

    [Fact]
    public void MoreThanMaxTokens_IsTooLong()
    {
        var text = "1" + string.Concat(Enumerable.Repeat("+1", Parser.MaxTokens / 2));   // 501 tokens

        var error = Should.Throw<ParseError>(() => Parse(text));

        error.Kind.ShouldBe(ErrorKind.TooLong);
        error.Position.ShouldBeNull();
    }

    private static ParseNode Parse(string text) => new Parser().Parse(new Lexer().Tokenize(text));

    /// <summary>A bracketed text form, e.g. E(T(F(2)) + ...), to compare trees structurally.</summary>
    private static string Shape(ParseNode node) =>
        node.IsTerminal ? node.Label : $"{node.Symbol}({string.Join(" ", node.Children.Select(Shape))})";
}
