namespace Expr.Core.Layout;

using Expr.Core.Trees;

/// <summary>The positions of every node of one tree.</summary>
/// <param name="Positions">Every node → its position. Keys are compared by reference.</param>
/// <param name="LeafCount">Number of leaves = width of the tree in slots.</param>
/// <param name="Depth">Depth of the deepest node.</param>
public sealed record TreeLayout(IReadOnlyDictionary<ITreeNode, LayoutPoint> Positions, int LeafCount, int Depth)
{
    /// <summary>
    /// Specification §6.2: leaves get consecutive x values from left to right, each parent is centered above
    /// its children, y is the depth. Works for derivation trees and ASTs. Owner: B (task B-03).
    /// </summary>
    public static TreeLayout Compute(ITreeNode root) =>
        throw new NotImplementedException("B-03: TreeLayout");
}
