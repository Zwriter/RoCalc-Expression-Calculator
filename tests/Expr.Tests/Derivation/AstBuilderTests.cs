namespace Expr.Tests.Derivation;

using Expr.Core.Ast;
using Expr.Tests.Fixtures;
using Shouldly;

/// <summary>Owner: B.</summary>
public class AstBuilderTests
{
    [Fact(Skip = Pending.B02)]
    public void TwoPlusThreeTimesFour_KeepsOnlyOperatorsAndNumbers()
    {
        var ast = AstBuilder.Build(SampleTrees.TwoPlusThreeTimesFour());

        Shape(ast).ShouldBe("+(2 *(3 4))");
    }

    [Fact(Skip = Pending.B02)]
    public void Parentheses_Disappear()
    {
        var ast = AstBuilder.Build(SampleTrees.ParenthesizedSumTimesFour());

        Shape(ast).ShouldBe("*(+(2 3) 4)");
    }

    private static string Shape(AstNode node) =>
        node.IsTerminal ? node.Label : $"{node.Label}({string.Join(" ", node.Children.Select(Shape))})";
}
