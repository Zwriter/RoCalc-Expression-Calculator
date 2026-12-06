namespace Expr.Core.Lexing;

using Expr.Core.Errors;

public interface ILexer
{
    /// <summary>
    /// Splits <paramref name="text"/> into tokens, skipping whitespace. The list always ends with one
    /// <see cref="TokenKind.End"/> token.
    /// </summary>
    /// <exception cref="ParseError">
    /// <see cref="ErrorKind.EmptyInput"/> for empty or whitespace-only text,
    /// <see cref="ErrorKind.UnknownCharacter"/> for any character outside the alphabet,
    /// <see cref="ErrorKind.Overflow"/> for a number that does not fit in <see cref="decimal"/>.
    /// </exception>
    IReadOnlyList<Token> Tokenize(string text);
}
