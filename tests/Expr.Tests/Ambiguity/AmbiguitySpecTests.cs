namespace Expr.Tests.Ambiguity;

using Expr.Core.Ambiguity;
using Expr.Core.Errors;
using Expr.Core.Lexing;
using Shouldly;

/// <summary>Specification §9, ambiguous mode. Owner: B.</summary>
public class AmbiguitySpecTests
{
    [Theory(Skip = Pending.B04)]
    [MemberData(nameof(SpecCases.Ambiguous), MemberType = typeof(SpecCases))]
    public void Expression_HasTheExpectedTreesAndValues(string text, int treeCount, decimal[] values)
    {
        var trees = AmbiguityEnumerator.Enumerate(new Lexer().Tokenize(text));

        trees.Count.ShouldBe(treeCount);
        trees.Select(t => t.Value!.Value).Order().ShouldBe(values);
    }

    [Fact(Skip = Pending.B04)]
    public void MoreThanFourOperators_IsRefused()
    {
        var tokens = new Lexer().Tokenize("1 + 1 + 1 + 1 + 1 + 1");

        Should.Throw<ParseError>(() => AmbiguityEnumerator.Enumerate(tokens)).Kind.ShouldBe(ErrorKind.TooManyOperators);
    }

    [Fact(Skip = Pending.B04)]
    public void Parentheses_AreRefused()
    {
        var tokens = new Lexer().Tokenize("(1 + 2) * 3");

        Should.Throw<ParseError>(() => AmbiguityEnumerator.Enumerate(tokens)).Kind.ShouldBe(ErrorKind.ParenthesesNotAllowed);
    }
}
