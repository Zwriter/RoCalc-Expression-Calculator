namespace Expr.Core.Derivation;

using Expr.Core.Parsing;

/// <summary>
/// Computes the leftmost derivation from a finished tree (specification §6.2): start from [root] and keep
/// replacing the leftmost nonterminal with its children. The replacement order is the preorder of the tree.
/// Owner: B (task B-01). See contract 01, section 5.
/// </summary>
public static class DerivationBuilder
{
    /// <summary>
    /// Returns one step per expanded nonterminal, plus a final row with only terminals.
    /// For 2 + 3 * 4 this gives the 9 rows of the specification's table.
    /// </summary>
    public static IReadOnlyList<DerivationStep> Build(ParseNode root) =>
        throw new NotImplementedException("B-01: DerivationBuilder");

    /// <summary>The rule applied at <paramref name="node"/>, e.g. "T → T * F"; "F → n (3)" for a number.</summary>
    public static string RuleText(ParseNode node) =>
        throw new NotImplementedException("B-01: DerivationBuilder.RuleText");
}
