namespace Expr.Core;

using Expr.Core.Errors;
using Expr.Core.Evaluation;
using Expr.Core.Lexing;
using Expr.Core.Parsing;

/// <summary>
/// Runs the whole pipeline (text → tokens → tree → value) and never throws for bad input.
/// Both screens (the teaching calculator and the pocket calculator) use this one entry point.
/// </summary>
public sealed class ExpressionAnalyzer
{
    private readonly ILexer _lexer;
    private readonly IParser _parser;
    private readonly IEvaluator _evaluator;

    public ExpressionAnalyzer()
        : this(new Lexer(), new Parser(), new Evaluator())
    {
    }

    public ExpressionAnalyzer(ILexer lexer, IParser parser, IEvaluator evaluator)
    {
        _lexer = lexer;
        _parser = parser;
        _evaluator = evaluator;
    }

    public ExpressionAnalysis Analyze(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        IReadOnlyList<Token>? tokens = null;
        ParseNode? tree = null;
        try
        {
            tokens = _lexer.Tokenize(text);
            tree = _parser.Parse(tokens);
            var evaluation = _evaluator.Evaluate(tree);
            return new ExpressionAnalysis(text, tokens, tree, evaluation, null);
        }
        catch (ParseError error)
        {
            return new ExpressionAnalysis(text, tokens, tree, null, error);
        }
    }
}
