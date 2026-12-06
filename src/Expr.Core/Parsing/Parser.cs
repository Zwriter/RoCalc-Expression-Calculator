namespace Expr.Core.Parsing;

using Expr.Core.Lexing;

/// <summary>
/// Recursive-descent parser with one method per nonterminal (SN-01): ParseE, ParseT, ParseF.
/// Owner: A (task A-02). See contract 01, section 3.
/// </summary>
public sealed class Parser : IParser
{
    public ParseNode Parse(IReadOnlyList<Token> tokens) =>
        throw new NotImplementedException("A-02: Parser");
}
