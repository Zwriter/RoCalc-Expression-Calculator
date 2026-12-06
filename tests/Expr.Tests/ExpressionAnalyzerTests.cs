namespace Expr.Tests;

using Expr.Core;
using Expr.Core.Errors;
using Expr.Core.Evaluation;
using Expr.Core.Lexing;
using Expr.Core.Parsing;
using Expr.Tests.Fixtures;
using Shouldly;

/// <summary>The pipeline glue, tested with fakes so it does not wait for A-01…A-03.</summary>
public class ExpressionAnalyzerTests
{
    private static readonly IReadOnlyList<Token> _someTokens = [new Token(TokenKind.End, "", 1)];

    [Fact]
    public void Success_FillsEveryStage()
    {
        var tree = SampleTrees.TwoPlusThreeTimesFour();
        var result = new EvalResult(14m, new Dictionary<ParseNode, decimal>(), []);
        var analyzer = new ExpressionAnalyzer(new FakeLexer(_someTokens), new FakeParser(tree), new FakeEvaluator(result));

        var analysis = analyzer.Analyze("2 + 3 * 4");

        analysis.Succeeded.ShouldBeTrue();
        analysis.Tokens.ShouldBeSameAs(_someTokens);
        analysis.Tree.ShouldBeSameAs(tree);
        analysis.Evaluation!.Value.ShouldBe(14m);
    }

    [Fact]
    public void LexerError_StopsBeforeParsing()
    {
        var error = new ParseError(ErrorKind.UnknownCharacter, 3, "$");
        var analyzer = new ExpressionAnalyzer(new FakeLexer(error), new FakeParser(null), new FakeEvaluator(null));

        var analysis = analyzer.Analyze("2 $ 3");

        analysis.Succeeded.ShouldBeFalse();
        analysis.Error.ShouldBeSameAs(error);
        analysis.Tokens.ShouldBeNull();
        analysis.Tree.ShouldBeNull();
    }

    [Fact]
    public void EvaluationError_KeepsTokensAndTree()
    {
        var tree = SampleTrees.TwoPlusThreeTimesFour();
        var error = new ParseError(ErrorKind.DivisionByZero, 3);
        var analyzer = new ExpressionAnalyzer(new FakeLexer(_someTokens), new FakeParser(tree), new FakeEvaluator(error));

        var analysis = analyzer.Analyze("5 / 0");

        analysis.Error!.Kind.ShouldBe(ErrorKind.DivisionByZero);
        analysis.Tokens.ShouldNotBeNull();
        analysis.Tree.ShouldBeSameAs(tree);
        analysis.Evaluation.ShouldBeNull();
    }

    private sealed class FakeLexer(object outcome) : ILexer
    {
        public IReadOnlyList<Token> Tokenize(string text) =>
            outcome as IReadOnlyList<Token> ?? throw (ParseError)outcome;
    }

    private sealed class FakeParser(ParseNode? tree) : IParser
    {
        public ParseNode Parse(IReadOnlyList<Token> tokens) => tree ?? throw new InvalidOperationException("Not reached");
    }

    private sealed class FakeEvaluator(object? outcome) : IEvaluator
    {
        public EvalResult Evaluate(ParseNode root) => outcome switch
        {
            EvalResult result => result,
            ParseError error => throw error,
            _ => throw new InvalidOperationException("Not reached"),
        };
    }
}
