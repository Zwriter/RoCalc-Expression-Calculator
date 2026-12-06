namespace Expr.Core.Errors;

/// <summary>
/// The only exception Core throws for bad user input (lexing, parsing, evaluation).
/// <see cref="Exception.Message"/> is the Romanian text from <see cref="ErrorMessages"/>, ready for display.
/// Tests should assert on <see cref="Kind"/> and <see cref="Position"/>, not on the message.
/// </summary>
public sealed class ParseError : Exception
{
    public ParseError(ErrorKind kind, int? position = null, string? found = null, int? relatedPosition = null)
        : base(ErrorMessages.Format(kind, position, found, relatedPosition))
    {
        Kind = kind;
        Position = position;
        Found = found;
        RelatedPosition = relatedPosition;
    }

    public ErrorKind Kind { get; }

    /// <summary>1-based position to mark with ^ in the UI, or null when there is no single position.</summary>
    public int? Position { get; }

    /// <summary>The offending text ("$", ")", "3"), or null at the end of the input.</summary>
    public string? Found { get; }

    /// <summary>A second position the message refers to (the unclosed "(").</summary>
    public int? RelatedPosition { get; }
}
