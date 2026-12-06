namespace Expr.Core.Ambiguity;

using Expr.Core.Lexing;

/// <summary>
/// AM-01: lists every derivation tree of the ambiguous grammar for an expression.
/// Recursive idea (specification §3.4): pick each operator in turn as the root and combine every tree of the
/// left part with every tree of the right part. The number of trees is a Catalan number (2 operators → 2, 3 → 5).
/// Owner: B (task B-04). See contract 01, section 7.
/// </summary>
public static class AmbiguityEnumerator
{
    public const int MaxOperators = 4;

    /// <summary>Returns the trees in a stable order: root operator from left to right, then recursively.</summary>
    /// <param name="tokens">Lexer output: n (op n)* followed by End.</param>
    /// <exception cref="Errors.ParseError">
    /// <see cref="Errors.ErrorKind.ParenthesesNotAllowed"/>, <see cref="Errors.ErrorKind.TooManyOperators"/>,
    /// or the usual <see cref="Errors.ErrorKind.ExpectedOperand"/> / <see cref="Errors.ErrorKind.ExpectedOperator"/>.
    /// </exception>
    public static IReadOnlyList<AmbiguousTree> Enumerate(IReadOnlyList<Token> tokens) =>
        throw new NotImplementedException("B-04: AmbiguityEnumerator");
}
