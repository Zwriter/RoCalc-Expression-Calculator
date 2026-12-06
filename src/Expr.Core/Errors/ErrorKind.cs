namespace Expr.Core.Errors;

public enum ErrorKind
{
    /// <summary>The input is empty or only whitespace.</summary>
    EmptyInput,

    /// <summary>A character outside the alphabet. <c>Found</c> holds it.</summary>
    UnknownCharacter,

    /// <summary>A number or "(" was expected. <c>Found</c> is null at the end of the input.</summary>
    ExpectedOperand,

    /// <summary>An operator (or the end) was expected, but another token came.</summary>
    ExpectedOperator,

    /// <summary>A "(" was never closed. <c>RelatedPosition</c> is the position of that "(".</summary>
    MissingClosingParen,

    DivisionByZero,

    /// <summary>A number or an intermediate result does not fit in <see cref="decimal"/>.</summary>
    Overflow,

    /// <summary>"^" with an exponent that is not a whole number (bonus BX-02).</summary>
    NonIntegerExponent,

    /// <summary>More than <c>Parser.MaxTokens</c> tokens; bounds tree depth so recursion cannot overflow the stack.</summary>
    TooLong,

    /// <summary>Ambiguous mode only: more than <c>AmbiguityEnumerator.MaxOperators</c> operators.</summary>
    TooManyOperators,

    /// <summary>Ambiguous mode only: the grammar E → E + E | E * E | n has no parentheses.</summary>
    ParenthesesNotAllowed,
}
