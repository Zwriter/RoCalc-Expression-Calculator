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

        private ParseNode ParseF()
        {
            switch (Current.Kind)
            {
                case TokenKind.Number:
                    return ParseNode.Nonterminal(Factor, Take());
                case TokenKind.LParen:
                    var open = Take();
                    var inner = ParseE();
                    return ParseNode.Nonterminal(Factor, open, inner, TakeClosing(open));
                case TokenKind.End:
                    throw new ParseError(ErrorKind.ExpectedOperand, Current.Position);
                default:
                    throw new ParseError(ErrorKind.ExpectedOperand, Current.Position, Current.Text);
            }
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
