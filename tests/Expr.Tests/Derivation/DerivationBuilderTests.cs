namespace Expr.Tests.Derivation;

using Expr.Core.Derivation;
using Expr.Tests.Fixtures;
using Shouldly;

/// <summary>The table from specification §2. Owner: B.</summary>
public class DerivationBuilderTests
{
    [Fact(Skip = Pending.B01)]
    public void TwoPlusThreeTimesFour_GivesTheNineRowsOfTheSpecification()
    {
        var steps = DerivationBuilder.Build(SampleTrees.TwoPlusThreeTimesFour());

        steps.Select(Form).ShouldBe(new[]
        {
            "E", "E + T", "T + T", "F + T", "2 + T", "2 + T * F", "2 + F * F", "2 + 3 * F", "2 + 3 * 4",
        });
        steps.Select(s => s.Rule).ShouldBe(new[]
        {
            "E → E + T", "E → T", "T → F", "F → n (2)", "T → T * F", "T → F", "F → n (3)", "F → n (4)", "",
        });
    }

    [Fact(Skip = Pending.B01)]
    public void ExpandedIndex_PointsAtTheLeftmostNonterminal()
    {
        var steps = DerivationBuilder.Build(SampleTrees.TwoPlusThreeTimesFour());

        steps[4].ExpandedIndex.ShouldBe(2);   // "2 + T": the T
        steps[^1].ExpandedIndex.ShouldBe(-1);
        steps[^1].Expanded.ShouldBeNull();
    }

    private static string Form(DerivationStep step) => string.Join(" ", step.SententialForm.Select(n => n.Label));
}
