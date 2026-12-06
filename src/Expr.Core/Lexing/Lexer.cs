namespace Expr.Core.Lexing;

using System.Globalization;
using Expr.Core.Errors;

public sealed class Lexer : ILexer
{
    public IReadOnlyList<Token> Tokenize(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ParseError(ErrorKind.EmptyInput);
        }

        var tokens = new List<Token>();
        var index = 0;
        while (index < text.Length)
        {
            var current = text[index];
            if (char.IsWhiteSpace(current))
            {
                index++;
            }
            else if (char.IsAsciiDigit(current))
            {
                tokens.Add(ReadNumber(text, ref index));
            }
            else
            {
                tokens.Add(ReadSymbol(text, index));
                index++;
            }
        }

        tokens.Add(new Token(TokenKind.End, string.Empty, text.Length + 1));
        return tokens;
    }

    private static Token ReadNumber(string text, ref int index)
    {
        var start = index;
        SkipDigits(text, ref index);
        if (index + 1 < text.Length && text[index] == '.' && char.IsAsciiDigit(text[index + 1]))
        {
            index++;
            SkipDigits(text, ref index);
        }

        var digits = text[start..index];
        if (!decimal.TryParse(digits, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out _))
        {
            throw new ParseError(ErrorKind.Overflow, start + 1, digits);
        }

        return new Token(TokenKind.Number, digits, start + 1);
    }

    private static void SkipDigits(string text, ref int index)
    {
        while (index < text.Length && char.IsAsciiDigit(text[index]))
        {
            index++;
        }
    }

    private static Token ReadSymbol(string text, int index)
    {
        var kind = text[index] switch
        {
            '+' => TokenKind.Plus,
            '-' => TokenKind.Minus,
            '*' => TokenKind.Star,
            '/' => TokenKind.Slash,
            '^' => TokenKind.Caret,
            '(' => TokenKind.LParen,
            ')' => TokenKind.RParen,
            _ => throw UnknownCharacter(text, index),
        };

        return new Token(kind, text[index].ToString(), index + 1);
    }

    private static ParseError UnknownCharacter(string text, int index)
    {
        var found = char.IsSurrogatePair(text, index) ? text.Substring(index, 2) : text[index].ToString();
        return new ParseError(ErrorKind.UnknownCharacter, index + 1, found);
    }
}
