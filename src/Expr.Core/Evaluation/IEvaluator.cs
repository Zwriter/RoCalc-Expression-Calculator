namespace Expr.Core.Evaluation;

using Expr.Core.Errors;
using Expr.Core.Parsing;

public interface IEvaluator
{
    /// <summary>
    /// Evaluates a tree in postorder (EV-01). Works on any tree made of these shapes, whatever the symbol
    /// names, so it also evaluates the ambiguous-grammar trees:
    /// a "n" leaf; a node with one child; a node with children [left, operator leaf, right];
    /// a node with children ["(", inner, ")"].
    /// </summary>
    /// <exception cref="ParseError"><see cref="ErrorKind.DivisionByZero"/> or <see cref="ErrorKind.Overflow"/>.</exception>
    EvalResult Evaluate(ParseNode root);
}
