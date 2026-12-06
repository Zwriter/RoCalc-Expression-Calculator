namespace Expr.Core.Lexing;

public enum TokenKind
{
    Number,
    Plus,
    Minus,
    Star,
    Slash,
    LParen,
    RParen,

    /// <summary>Always the last token. Its position is one past the last character.</summary>
    End,
}
