namespace Expr.Tests.Errors;

using Expr.Core.Errors;
using Shouldly;

/// <summary>The exact Romanian texts from specification §9 (contract 01, section 6).</summary>
public class ErrorMessagesTests
{
    [Theory]
    [InlineData(ErrorKind.EmptyInput, null, null, null, "Introduceți o expresie")]
    [InlineData(ErrorKind.UnknownCharacter, 3, "$", null, "Caracter necunoscut «$» la poziția 3")]
    [InlineData(ErrorKind.ExpectedOperand, 4, null, null, "La sfârșitul expresiei: aștept un număr sau «(»")]
    [InlineData(ErrorKind.ExpectedOperand, 1, ")", null, "Poziția 1: aștept un număr sau «(», am găsit «)»")]
    [InlineData(ErrorKind.ExpectedOperator, 3, "3", null, "Poziția 3: aștept un operator, am găsit «3»")]
    [InlineData(ErrorKind.MissingClosingParen, 7, null, 1, "Lipsește «)» pentru paranteza deschisă la poziția 1")]
    [InlineData(ErrorKind.DivisionByZero, 3, null, null, "Împărțire la zero")]
    [InlineData(ErrorKind.NonIntegerExponent, 3, null, null, "Exponentul trebuie să fie un număr întreg")]
    [InlineData(ErrorKind.TooLong, null, null, null, "Expresia este prea lungă: cel mult 500 de numere, operatori și paranteze")]
    public void Format_MatchesTheSpecification(ErrorKind kind, int? position, string? found, int? related, string expected)
    {
        ErrorMessages.Format(kind, position, found, related).ShouldBe(expected);
    }

    [Fact]
    public void EveryKind_HasAMessage()
    {
        foreach (var kind in Enum.GetValues<ErrorKind>())
        {
            ErrorMessages.Format(kind, 1, "x", 1).ShouldNotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public void ParseError_CarriesItsDataAndMessage()
    {
        var error = new ParseError(ErrorKind.MissingClosingParen, position: 7, relatedPosition: 1);

        error.Kind.ShouldBe(ErrorKind.MissingClosingParen);
        error.Position.ShouldBe(7);
        error.RelatedPosition.ShouldBe(1);
        error.Found.ShouldBeNull();
        error.Message.ShouldBe("Lipsește «)» pentru paranteza deschisă la poziția 1");
    }
}
