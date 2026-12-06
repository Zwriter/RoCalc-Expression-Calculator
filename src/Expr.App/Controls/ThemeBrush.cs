namespace Expr.App.Controls;

using Avalonia.Controls;
using Avalonia.Media;

/// <summary>Looks up a theme brush (Themes/Styles.axaml, Themes/Tokens.axaml) for controls that paint in code.</summary>
public static class ThemeBrush
{
    public static IBrush Find(Control control, string key, IBrush fallback) =>
        control.TryFindResource(key, control.ActualThemeVariant, out var value) && value is IBrush brush ? brush : fallback;
}
