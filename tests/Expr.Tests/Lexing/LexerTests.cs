namespace Expr.Tests.Lexing;

using Expr.Core.Errors;
using Expr.Core.Lexing;
using Shouldly;

/// <summary>Owner: A.</summary>
public class LexerTests
{
    private readonly Lexer _lexer = new();

    [Fact(Skip = Pending.A01)]
    public void Tokens_KeepTheirKindTextAndPosition()
    {
        var tokens = _lexer.Tokenize("12 + (3)");

        tokens.ShouldBe(new[]
        {
            new Token(TokenKind.Number, "12", 1),
            new Token(TokenKind.Plus, "+", 4),
            new Token(TokenKind.LParen, "(", 6),
            new Token(TokenKind.Number, "3", 7),
            new Token(TokenKind.RParen, ")", 8),
            new Token(TokenKind.End, "", 9),
        });
    }

    [Fact(Skip = Pending.A01)]
    public void UnknownCharacter_ReportsItsPosition()
    {
        var error = Should.Throw<ParseError>(() => _lexer.Tokenize("2 $ 3"));

        error.Kind.ShouldBe(ErrorKind.UnknownCharacter);
        error.Position.ShouldBe(3);
        error.Found.ShouldBe("$");
    }

    [Fact(Skip = Pending.A01)]
    public void HugeNumber_IsAnOverflow()
    {
        var error = Should.Throw<ParseError>(() => _lexer.Tokenize(new string('9', 40)));

        error.Kind.ShouldBe(ErrorKind.Overflow);
    }
}
