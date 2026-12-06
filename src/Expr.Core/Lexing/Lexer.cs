namespace Expr.Core.Lexing;

/// <summary>Owner: A (task A-01). See contract 01, section 2.</summary>
public sealed class Lexer : ILexer
{
    public IReadOnlyList<Token> Tokenize(string text) =>
        throw new NotImplementedException("A-01: Lexer");
}
