namespace Expr.App.Controls;

using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Expr.Core.Trees;

/// <summary>
/// Draws a derivation tree or an AST (SN-03, SN-06) using <c>TreeLayout.Compute</c> for positions.
/// Owner: C (task C-03). See contract 02, section 3.
/// Placeholder for now: it only says whether a tree is set.
/// </summary>
public sealed class ParseTreeCanvas : Control
{
    public static readonly StyledProperty<ITreeNode?> RootProperty =
        AvaloniaProperty.Register<ParseTreeCanvas, ITreeNode?>(nameof(Root));

    static ParseTreeCanvas()
    {
        AffectsRender<ParseTreeCanvas>(RootProperty);
    }

    /// <summary>The tree to draw, or null for an empty canvas.</summary>
    public ITreeNode? Root
    {
        get => GetValue(RootProperty);
        set => SetValue(RootProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        // TODO C-03: lay out with TreeLayout.Compute(Root) and draw nodes, edges and labels.
        var message = Root is null ? "Arborele apare aici" : $"Arbore: {Root.Label} (desenarea urmează)";
        var brush = ThemeBrush.Find(this, "Brush.TextMuted", Brushes.Gray);
        var text = new FormattedText(message, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, Typeface.Default, 14, brush);
        context.DrawText(text, new Point((Bounds.Width - text.Width) / 2, (Bounds.Height - text.Height) / 2));
    }
}
