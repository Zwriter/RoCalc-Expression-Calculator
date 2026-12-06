namespace Expr.Core.Lexing;

/// <summary>A token produced by the lexer (LX-02).</summary>
/// <param name="Kind">What the token is.</param>
/// <param name="Text">The exact characters from the input ("" for <see cref="TokenKind.End"/>).</param>
/// <param name="Position">1-based position of the first character in the input.</param>
public sealed record Token(TokenKind Kind, string Text, int Position);
