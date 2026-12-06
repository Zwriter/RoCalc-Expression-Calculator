namespace Expr.Core.Layout;

/// <summary>A node position in abstract units. The UI multiplies by its own spacing.</summary>
/// <param name="X">Horizontal slot: leaves get 0, 1, 2, ...; a parent sits at the middle of its children.</param>
/// <param name="Depth">0 for the root, 1 for its children, and so on.</param>
public readonly record struct LayoutPoint(double X, int Depth);
