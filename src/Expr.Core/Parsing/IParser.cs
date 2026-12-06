namespace Expr.Core.Parsing;

using Expr.Core.Errors;
using Expr.Core.Lexing;

public interface IParser
{
    /// <summary>
    /// Builds the full derivation tree (root symbol "E") for the original left-recursive grammar,
    /// even though the implementation uses loops (specification §6.2).
    /// </summary>
    /// <param name="tokens">Output of <see cref="ILexer.Tokenize"/>, ending with <see cref="TokenKind.End"/>.</param>
    /// <exception cref="ParseError">
    /// <see cref="ErrorKind.ExpectedOperand"/>, <see cref="ErrorKind.ExpectedOperator"/> or
    /// <see cref="ErrorKind.MissingClosingParen"/>.
    /// </exception>
    ParseNode Parse(IReadOnlyList<Token> tokens);
}
