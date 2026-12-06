namespace Expr.Tests.Layout;

using Expr.Core.Layout;
using Expr.Core.Parsing;
using Expr.Tests.Fixtures;
using Shouldly;

/// <summary>Owner: B.</summary>
public class TreeLayoutTests
{
    [Fact(Skip = Pending.B03)]
    public void Leaves_GetConsecutiveSlots()
    {
        var root = SampleTrees.TwoPlusThreeTimesFour();
        var layout = TreeLayout.Compute(root);

        SampleTrees.Leaves(root).Select(n => layout.Positions[n].X).ShouldBe(new[] { 0d, 1d, 2d, 3d, 4d });
        layout.LeafCount.ShouldBe(5);
    }

    [Fact(Skip = Pending.B03)]
    public void Parent_IsCenteredAboveItsChildren()
    {
        var root = SampleTrees.TwoPlusThreeTimesFour();
        var layout = TreeLayout.Compute(root);

        var first = layout.Positions[root.Children[0]].X;
        var last = layout.Positions[root.Children[^1]].X;
        layout.Positions[root].X.ShouldBe((first + last) / 2);
        layout.Positions[root].Depth.ShouldBe(0);
    }

    [Fact(Skip = Pending.B03)]
    public void NoTwoNodes_ShareAPosition()
    {
        ParseNode root = SampleTrees.ParenthesizedSumTimesFour();
        var layout = TreeLayout.Compute(root);

        layout.Positions.Values.Distinct().Count().ShouldBe(layout.Positions.Count);
    }
}
