namespace Expr.Core.Parsing;

/// <summary>
/// Symbol names used in <see cref="ParseNode.Symbol"/>. They are grammar notation, not natural language.
/// <code>
/// E → E + T | E - T | T
/// T → T * F | T / F | F
/// F → ( E ) | n | - F | ( E ) ^ F | n ^ F
/// </code>
/// Terminals use their own text as the symbol ("+", "(", ...), except numbers, which use <see cref="Number"/>.
/// </summary>
public static class GrammarSymbols
{
    public const string Expression = "E";
    public const string Term = "T";
    public const string Factor = "F";
    public const string Number = "n";
}
