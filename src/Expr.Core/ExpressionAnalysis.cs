namespace Expr.Core;

using Expr.Core.Errors;
using Expr.Core.Evaluation;
using Expr.Core.Lexing;
using Expr.Core.Parsing;

/// <summary>Everything the UI shows for one expression. Fields after the failing stage are null.</summary>
/// <param name="Text">The input as typed.</param>
/// <param name="Tokens">Null only when lexing failed.</param>
/// <param name="Tree">Null when lexing or parsing failed.</param>
/// <param name="Evaluation">Null when any stage failed.</param>
/// <param name="Error">The first error, or null on success.</param>
public sealed record ExpressionAnalysis(
    string Text,
    IReadOnlyList<Token>? Tokens,
    ParseNode? Tree,
    EvalResult? Evaluation,
    ParseError? Error)
{
    public bool Succeeded => Error is null;
}
