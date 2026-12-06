namespace Expr.Tests.Evaluation;

using Expr.Core.Errors;
using Expr.Core.Evaluation;
using Expr.Core.Lexing;
using Expr.Core.Parsing;
using Expr.Tests.Fixtures;
using Shouldly;

/// <summary>Owner: A.</summary>
public class EvaluatorTests
{
    private readonly Evaluator _evaluator = new();

    [Fact]
    public void Order_IsPostorder()
    {
        var result = _evaluator.Evaluate(SampleTrees.TwoPlusThreeTimesFour());

        // Labels with their values, children before parents.
        result.Order.Select(n => $"{n.Label}={result.NodeValues[n]}").ShouldBe(new[]
        {
            "2=2", "F=2", "T=2", "E=2", "3=3", "F=3", "T=3", "4=4", "F=4", "T=12", "E=14",
        });
    }

    [Fact]
    public void OperatorAndParenthesisLeaves_HaveNoValue()
    {
        var root = SampleTrees.ParenthesizedSumTimesFour();
        var result = _evaluator.Evaluate(root);

        result.Value.ShouldBe(20m);
        SampleTrees.Leaves(root).Where(n => n.Symbol != GrammarSymbols.Number)
            .ShouldAllBe(n => !result.NodeValues.ContainsKey(n));
    }

    [Fact]
    public void AmbiguousShapedTree_IsEvaluatedBySymbolFreeShape()
    {
        // E(E(E(2) + E(3)) * E(4)) from the ambiguous grammar: (2 + 3) * 4.
        var sum = ParseNode.Nonterminal("E", E(Number("2", 1)), Op(TokenKind.Plus, "+", 3), E(Number("3", 5)));
        var root = ParseNode.Nonterminal("E", sum, Op(TokenKind.Star, "*", 7), E(Number("4", 9)));

        _evaluator.Evaluate(root).Value.ShouldBe(20m);
    }

    [Fact]
    public void EqualLookingLeaves_GetSeparateEntries()
    {
        var tree = new Parser().Parse(new Lexer().Tokenize("2 * 2"));

        _evaluator.Evaluate(tree).NodeValues.Count(kv => kv.Key.Symbol == GrammarSymbols.Number).ShouldBe(2);
    }

    [Fact]
    public void Division_KeepsDecimals()
    {
        _evaluator.Evaluate(Parse("10 / 4")).Value.ShouldBe(2.5m);
    }

    [Fact]
    public void DivisionByZero_PointsAtTheSlash()
    {
        var error = Should.Throw<ParseError>(() => _evaluator.Evaluate(Parse("1 + 6 / (3 - 3)")));

        error.Kind.ShouldBe(ErrorKind.DivisionByZero);
        error.Position.ShouldBe(7);
    }

    [Theory]
    [InlineData("79228162514264337593543950335 + 1")]
    [InlineData("79228162514264337593543950335 * 2")]
    [InlineData("0 - 79228162514264337593543950335 - 1")]
    public void ResultTooLarge_IsAnOverflow(string text)
    {
        var error = Should.Throw<ParseError>(() => _evaluator.Evaluate(Parse(text)));

        error.Kind.ShouldBe(ErrorKind.Overflow);
        error.Position.ShouldBeNull();
    }

    [Theory]
    [InlineData("2 ^ 0", "1")]
    [InlineData("0 ^ 0", "1")]
    [InlineData("10 ^ 28", "10000000000000000000000000000")]
    [InlineData("1 ^ 99999999999999999999", "1")]      // squaring keeps a huge exponent fast
    [InlineData("(0 - 1) ^ 3", "-1")]
    [InlineData("2 ^ -2", "0.25")]
    [InlineData("1.5 ^ 2", "2.25")]
    public void Power_IsExact(string text, string expected)
    {
        _evaluator.Evaluate(Parse(text)).Value.ShouldBe(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData("10 ^ 29")]
    [InlineData("2 ^ 1000")]
    [InlineData("0.5 ^ -1000")]
    public void PowerTooLarge_IsAnOverflow(string text)
    {
        Should.Throw<ParseError>(() => _evaluator.Evaluate(Parse(text))).Kind.ShouldBe(ErrorKind.Overflow);
    }

    [Fact]
    public void UnaryMinus_HasAValueButTheMinusLeafDoesNot()
    {
        var root = Parse("-3");
        var result = _evaluator.Evaluate(root);

        result.Value.ShouldBe(-3m);
        SampleTrees.Leaves(root).First().Label.ShouldBe("-");
        result.NodeValues.Keys.ShouldNotContain(SampleTrees.Leaves(root).First());
    }

    private static ParseNode Parse(string text) => new Parser().Parse(new Lexer().Tokenize(text));

    private static ParseNode E(ParseNode child) => ParseNode.Nonterminal("E", child);

    private static ParseNode Number(string text, int position) => ParseNode.Terminal(new Token(TokenKind.Number, text, position));

    private static ParseNode Op(TokenKind kind, string text, int position) => ParseNode.Terminal(new Token(kind, text, position));
}
