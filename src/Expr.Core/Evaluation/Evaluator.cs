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
                decimal.Parse(token.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture),
            [var only] => Visit(only, values, order),
            [{ Token.Kind: TokenKind.Minus }, var operand] => -Visit(operand, values, order),
            [{ Token.Kind: TokenKind.LParen }, var inner, { Token.Kind: TokenKind.RParen }] => Visit(inner, values, order),
            [{ Token.Kind: TokenKind.LParen }, var inner, { Token.Kind: TokenKind.RParen }, { Token: { } op }, var right] =>
                Apply(Visit(inner, values, order), op, Visit(right, values, order)),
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
                TokenKind.Caret => Power(left, right, op),
                _ => throw new InvalidOperationException($"Unexpected operator '{op.Text}'."),
            };
        }
        catch (OverflowException)
        {
            throw new ParseError(ErrorKind.Overflow);
        }
    }

    /// <summary>Exact power by squaring; decimal has no Pow, so only whole exponents (contract 01 §4).</summary>
    private static decimal Power(decimal x, decimal exponent, Token op)
    {
        if (exponent != decimal.Truncate(exponent))
        {
            throw new ParseError(ErrorKind.NonIntegerExponent, op.Position);
        }

        var result = 1m;
        var square = x;
        for (var n = Math.Abs(exponent); n > 0;)
        {
            if (n % 2 == 1)
            {
                result *= square;
            }

            n = decimal.Floor(n / 2);
            if (n > 0)
            {
                square *= square;   // only when still needed, so it cannot overflow needlessly
            }
        }

        if (exponent >= 0)
        {
            return result;
        }

        if (x == 0)
        {
            throw new ParseError(ErrorKind.DivisionByZero, op.Position);
        }

        // A tiny result (0.5 ^ 1000) rounds to zero; its inverse is too large for decimal.
        return result != 0 ? 1 / result : throw new ParseError(ErrorKind.Overflow);
    }
}
