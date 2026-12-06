namespace Expr.Tests.Lexing;

using Expr.Core.Errors;
using Expr.Core.Lexing;
using Shouldly;

/// <summary>Owner: A.</summary>
public class LexerTests
{
    private readonly Lexer _lexer = new();

    [Fact]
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

    [Theory]
    [InlineData("+", TokenKind.Plus)]
    [InlineData("-", TokenKind.Minus)]
    [InlineData("*", TokenKind.Star)]
    [InlineData("/", TokenKind.Slash)]
    [InlineData("^", TokenKind.Caret)]
    [InlineData("(", TokenKind.LParen)]
    [InlineData(")", TokenKind.RParen)]
    public void EveryOperatorAndParenthesis_HasItsKind(string text, TokenKind kind)
    {
        var tokens = _lexer.Tokenize(text);

        tokens[0].ShouldBe(new Token(kind, text, 1));
    }

    [Fact]
    public void NumbersNextToOperators_NeedNoSpaces()
    {
        var tokens = _lexer.Tokenize("12+3");

        tokens.Select(t => t.Text).ShouldBe(new[] { "12", "+", "3", "" });
        tokens.Select(t => t.Position).ShouldBe(new[] { 1, 3, 4, 5 });
    }

    [Theory]
    [InlineData("2", 2)]
    [InlineData("2 ", 3)]
    [InlineData("  2\t\n", 6)]
    public void End_IsOnePastTheLastCharacter(string text, int endPosition)
    {
        var tokens = _lexer.Tokenize(text);

        tokens.Count(t => t.Kind == TokenKind.End).ShouldBe(1);
        tokens[^1].ShouldBe(new Token(TokenKind.End, "", endPosition));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void EmptyInput_HasNoPosition(string text)
    {
        var error = Should.Throw<ParseError>(() => _lexer.Tokenize(text));

        error.Kind.ShouldBe(ErrorKind.EmptyInput);
        error.Position.ShouldBeNull();
    }

    [Fact]
    public void UnknownCharacter_ReportsItsPosition()
    {
        var error = Should.Throw<ParseError>(() => _lexer.Tokenize("2 $ 3"));

        error.Kind.ShouldBe(ErrorKind.UnknownCharacter);
        error.Position.ShouldBe(3);
        error.Found.ShouldBe("$");
    }

    [Theory]
    [InlineData("3.", 2, ".")]
    [InlineData(".5", 1, ".")]
    [InlineData("1.2.3", 4, ".")]
    [InlineData("2 x", 3, "x")]
    [InlineData("٣", 1, "٣")]       // a non-ASCII digit is not a number
    [InlineData("1 + 😀", 5, "😀")] // a surrogate pair is reported whole
    public void CharactersOutsideTheAlphabet_AreUnknown(string text, int position, string found)
    {
        var error = Should.Throw<ParseError>(() => _lexer.Tokenize(text));

        error.Kind.ShouldBe(ErrorKind.UnknownCharacter);
        error.Position.ShouldBe(position);
        error.Found.ShouldBe(found);
    }

    [Theory]
    [InlineData("3.5", "3.5")]
    [InlineData("0.25+1", "0.25")]
    [InlineData("10.0", "10.0")]
    public void Decimals_AreOneNumberToken(string text, string number)
    {
        _lexer.Tokenize(text)[0].ShouldBe(new Token(TokenKind.Number, number, 1));
    }

    [Fact]
    public void HugeNumber_IsAnOverflow()
    {
        var error = Should.Throw<ParseError>(() => _lexer.Tokenize(new string('9', 40)));

        error.Kind.ShouldBe(ErrorKind.Overflow);
    }

    [Fact]
    public void Overflow_PointsAtTheNumber()
    {
        var error = Should.Throw<ParseError>(() => _lexer.Tokenize("1 + " + new string('9', 40)));

        error.Kind.ShouldBe(ErrorKind.Overflow);
        error.Position.ShouldBe(5);
    }

    [Fact]
    public void LargestDecimal_IsStillANumber()
    {
        var tokens = _lexer.Tokenize("79228162514264337593543950335");

        tokens[0].Kind.ShouldBe(TokenKind.Number);
    }
}
