namespace Expr.Tests;

/// <summary>
/// Skip reasons for tests written ahead of their implementation (test-first, from specification §9).
/// When a task is merged, delete its Skip arguments; the tests must then pass.
/// </summary>
internal static class Pending
{
    public const string A01 = "Pending A-01 (Lexer)";
    public const string A02 = "Pending A-02 (Parser)";
    public const string A03 = "Pending A-03 (Evaluator)";
    public const string B01 = "Pending B-01 (DerivationBuilder)";
    public const string B02 = "Pending B-02 (AstBuilder)";
    public const string B03 = "Pending B-03 (TreeLayout)";
    public const string B04 = "Pending B-04 (AmbiguityEnumerator)";
}
