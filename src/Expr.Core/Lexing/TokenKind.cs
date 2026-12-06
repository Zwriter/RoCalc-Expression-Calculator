namespace Expr.Core.Lexing;

public enum TokenKind
{
    Number,
    Plus,
    Minus,
    Star,
    Slash,

    /// <summary>"^", power (bonus BX-02).</summary>
    Caret,
    LParen,
    RParen,

    /// <summary>Always the last token. Its position is one past the last character.</summary>
    End,
}
