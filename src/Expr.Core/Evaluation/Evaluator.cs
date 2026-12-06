namespace Expr.Core.Evaluation;

using System.Globalization;
using Expr.Core.Errors;
using Expr.Core.Lexing;
using Expr.Core.Parsing;

public sealed class Evaluator : IEvaluator
{
    public EvalResult Evaluate(ParseNode root)
    {
        ArgumentNullException.ThrowIfNull(root);
        var values = new Dictionary<ParseNode, decimal>(ReferenceEqualityComparer.Instance);
        var order = new List<ParseNode>();
        var value = Visit(root, values, order);
        return new EvalResult(value, values, order);
    }

    private static decimal Visit(ParseNode node, Dictionary<ParseNode, decimal> values, List<ParseNode> order)
    {
        var children = node.Children;
        var value = children switch
        {
            [] when node.Token is { Kind: TokenKind.Number } token =>
                decimal.Parse(token.Text, NumberStyles.None, CultureInfo.InvariantCulture),
            [var only] => Visit(only, values, order),
            [{ Token.Kind: TokenKind.LParen }, var inner, { Token.Kind: TokenKind.RParen }] => Visit(inner, values, order),
            [var left, { Token: { } op }, var right] =>
                Apply(Visit(left, values, order), op, Visit(right, values, order)),
            _ => throw new InvalidOperationException($"Unexpected tree shape at '{node.Label}'."),
        };

        values.Add(node, value);
        order.Add(node);
        return value;
    }

    private static decimal Apply(decimal left, Token op, decimal right)
    {
        try
        {
            return op.Kind switch
            {
                TokenKind.Plus => left + right,
                TokenKind.Minus => left - right,
                TokenKind.Star => left * right,
                TokenKind.Slash when right == 0 => throw new ParseError(ErrorKind.DivisionByZero, op.Position),
                TokenKind.Slash => left / right,
                _ => throw new InvalidOperationException($"Unexpected operator '{op.Text}'."),
            };
        }
        catch (OverflowException)
        {
            throw new ParseError(ErrorKind.Overflow);
        }
    }
}
