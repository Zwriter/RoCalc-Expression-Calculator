namespace Expr.App.ViewModels;

using Expr.Core.Lexing;

/// <summary>Display names of token kinds for the token panel (LX-02 uses these Romanian names).</summary>
public static class TokenNames
{
    public static string Of(TokenKind kind) => kind switch
    {
        TokenKind.Number => "NUMĂR",
        TokenKind.Plus => "PLUS",
        TokenKind.Minus => "MINUS",
        TokenKind.Star => "ORI",
        TokenKind.Slash => "ÎMPĂRȚIT",
        TokenKind.Caret => "PUTERE",
        TokenKind.LParen => "PAR_DESCHISĂ",
        TokenKind.RParen => "PAR_ÎNCHISĂ",
        TokenKind.End => "SFÂRȘIT",
        _ => kind.ToString(),
    };
}
