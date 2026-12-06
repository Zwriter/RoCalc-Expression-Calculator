namespace Expr.Tests;

using Expr.Core.Errors;

/// <summary>The test tables from specification §9, shared by every test class.</summary>
public static class SpecCases
{
    /// <summary>Valid expressions and their values.</summary>
    public static TheoryData<string, decimal> Valid => new()
    {
        { "2 + 3 * 4", 14m },      // precedence
        { "(2 + 3) * 4", 20m },    // parentheses
        { "8 - 3 - 2", 3m },       // left associativity
        { "100 / 10 / 5", 2m },    // left associativity of division
        { "2 * (3 + 4) * 5", 70m },
        { "((7))", 7m },
        { "42", 42m },             // E ⇒ T ⇒ F ⇒ n

        // Bonus BX-01 / BX-02.
        { "2 ^ 3 ^ 2", 512m },     // right associativity
        { "-2 ^ 2", -4m },         // ^ binds tighter than unary minus
        { "2 ^ -1", 0.5m },
        { "(1 + 1) ^ 3", 8m },
        { "2 * 3 ^ 2", 18m },      // ^ binds tighter than *
        { "-(1 + 2)", -3m },
        { "2 - -3", 5m },
        { "0.1 + 0.2", 0.3m },     // decimal, not binary floating point
        { "3.5 * 2", 7m },
    };

    /// <summary>Invalid inputs: expected error kind and 1-based position (null when there is none).</summary>
    public static TheoryData<string, ErrorKind, int?> Invalid => new()
    {
        { "2 +", ErrorKind.ExpectedOperand, 4 },          // at the End token
        { "(2 + 3", ErrorKind.MissingClosingParen, 7 },   // marked at the end; RelatedPosition = 1
        { "2 3", ErrorKind.ExpectedOperator, 3 },
        { "2 $ 3", ErrorKind.UnknownCharacter, 3 },
        { ") 2", ErrorKind.ExpectedOperand, 1 },
        { "5 / 0", ErrorKind.DivisionByZero, 3 },          // the "/" token
        { "", ErrorKind.EmptyInput, null },
        { "   ", ErrorKind.EmptyInput, null },

        // Bonus BX-01 / BX-02.
        { "2 ^ 0.5", ErrorKind.NonIntegerExponent, 3 },
        { "0 ^ -1", ErrorKind.DivisionByZero, 3 },
        { "2 ^ ^ 3", ErrorKind.ExpectedOperand, 5 },
        { "3.", ErrorKind.UnknownCharacter, 2 },
        { ".5", ErrorKind.UnknownCharacter, 1 },
    };

    /// <summary>Ambiguous mode: number of trees and the sorted list of their values.</summary>
    public static TheoryData<string, int, decimal[]> Ambiguous => new()
    {
        { "2 + 3 * 4", 2, [14m, 20m] },
        { "1 - 2 - 3", 2, [-4m, 2m] },
        { "1 + 2 + 3 + 4", 5, [10m, 10m, 10m, 10m, 10m] },
        { "1 * 2 + 3 * 4", 5, [14m, 14m, 20m, 20m, 20m] },
    };
}
