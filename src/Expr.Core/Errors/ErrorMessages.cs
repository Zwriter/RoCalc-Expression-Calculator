namespace Expr.Core.Errors;

using Expr.Core.Parsing;

/// <summary>
/// The single place where user-facing error text lives. The texts are in Romanian (specification §5);
/// everything else in the code stays in English. The exact wording is part of contract 01, section 6.
/// </summary>
public static class ErrorMessages
{
    public static string Format(ErrorKind kind, int? position, string? found, int? relatedPosition) => kind switch
    {
        ErrorKind.EmptyInput => "Introduceți o expresie",
        ErrorKind.UnknownCharacter => $"Caracter necunoscut «{found}» la poziția {position}",
        ErrorKind.ExpectedOperand when found is null => "La sfârșitul expresiei: aștept un număr sau «(»",
        ErrorKind.ExpectedOperand => $"Poziția {position}: aștept un număr sau «(», am găsit «{found}»",
        ErrorKind.ExpectedOperator => $"Poziția {position}: aștept un operator, am găsit «{found}»",
        ErrorKind.MissingClosingParen => $"Lipsește «)» pentru paranteza deschisă la poziția {relatedPosition}",
        ErrorKind.DivisionByZero => "Împărțire la zero",
        ErrorKind.Overflow => "Depășire: numărul este prea mare",
        ErrorKind.NonIntegerExponent => "Exponentul trebuie să fie un număr întreg",
        ErrorKind.TooLong => $"Expresia este prea lungă: cel mult {Parser.MaxTokens} de numere, operatori și paranteze",
        ErrorKind.TooManyOperators => "Modul ambiguu acceptă cel mult 4 operatori",
        ErrorKind.ParenthesesNotAllowed => "Gramatica ambiguă nu conține paranteze",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };
}
