namespace Expr.Core.Parsing;

using Expr.Core.Errors;
using Expr.Core.Lexing;
using static Expr.Core.Parsing.GrammarSymbols;

public sealed class Parser : IParser
{
    public const int MaxTokens = 500;

    public ParseNode Parse(IReadOnlyList<Token> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        if (tokens.Count - 1 > MaxTokens)
        {
            throw new ParseError(ErrorKind.TooLong);
        }

        return new Run(tokens).ParseAll();
    }

    private sealed class Run(IReadOnlyList<Token> tokens)
    {
        private int _index;

        private Token Current => tokens[_index];

        public ParseNode ParseAll()
        {
            var root = ParseE();
            if (Current.Kind != TokenKind.End)
            {
                throw new ParseError(ErrorKind.ExpectedOperator, Current.Position, Current.Text);
            }

            return root;
        }

        private ParseNode ParseE()
        {
            var left = ParseNode.Nonterminal(Expression, ParseT());
            while (Current.Kind is TokenKind.Plus or TokenKind.Minus)
            {
                var op = Take();
                left = ParseNode.Nonterminal(Expression, left, op, ParseT());
            }

            return left;
        }

        private ParseNode ParseT()
        {
            var left = ParseNode.Nonterminal(Term, ParseF());
            while (Current.Kind is TokenKind.Star or TokenKind.Slash)
            {
                var op = Take();
                left = ParseNode.Nonterminal(Term, left, op, ParseF());
            }

            return left;
        }

        /// <summary>F → ( E ) | n | - F | ( E ) ^ F | n ^ F. Recursing on the right makes "^" right-associative.</summary>
        private ParseNode ParseF()
        {
            if (Current.Kind == TokenKind.Minus)
            {
                var minus = Take();
                return ParseNode.Nonterminal(Factor, minus, ParseF());
            }

            var children = new List<ParseNode>(5);
            switch (Current.Kind)
            {
                case TokenKind.Number:
                    children.Add(Take());
                    break;
                case TokenKind.LParen:
                    var open = Take();
                    children.AddRange([open, ParseE(), TakeClosing(open)]);
                    break;
                case TokenKind.End:
                    throw new ParseError(ErrorKind.ExpectedOperand, Current.Position);
                default:
                    throw new ParseError(ErrorKind.ExpectedOperand, Current.Position, Current.Text);
            }

            if (Current.Kind == TokenKind.Caret)
            {
                children.AddRange([Take(), ParseF()]);
            }

            return ParseNode.Nonterminal(Factor, [.. children]);
        }

        private ParseNode TakeClosing(ParseNode open) => Current.Kind switch
        {
            TokenKind.RParen => Take(),
            TokenKind.End => throw new ParseError(
                ErrorKind.MissingClosingParen, Current.Position, relatedPosition: open.Token!.Position),
            _ => throw new ParseError(ErrorKind.ExpectedOperator, Current.Position, Current.Text),
        };

        private ParseNode Take() => ParseNode.Terminal(tokens[_index++]);
    }
}
