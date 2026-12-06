namespace Expr.App.ViewModels;

using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Expr.Core;
using Expr.Core.Parsing;

/// <summary>
/// The pocket calculator (specification §4): keys build the expression, "=" analyzes it with the same Core.
/// Owner: C (task C-07). Next: error caret on the display, "Arată cum am calculat" dialog.
/// </summary>
public sealed partial class PocketCalculatorViewModel : ObservableObject
{
    private const int HistorySize = 10;

    private readonly ExpressionAnalyzer _analyzer;

    [ObservableProperty]
    private string _display = string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    /// <summary>The tree of the last successful calculation, for "Arată cum am calculat".</summary>
    [ObservableProperty]
    private ParseNode? _lastTree;

    public PocketCalculatorViewModel(ExpressionAnalyzer analyzer)
    {
        _analyzer = analyzer;
    }

    /// <summary>Most recent first, at most <see cref="HistorySize"/> entries.</summary>
    public ObservableCollection<HistoryEntry> History { get; } = [];

    [RelayCommand]
    private void Append(string key)
    {
        ErrorMessage = null;
        Display += key;
    }

    [RelayCommand]
    private void Backspace()
    {
        ErrorMessage = null;
        if (Display.Length > 0)
        {
            Display = Display[..^1];
        }
    }

    [RelayCommand]
    private void Clear()
    {
        ErrorMessage = null;
        Display = string.Empty;
    }

    [RelayCommand]
    private void Evaluate()
    {
        ExpressionAnalysis analysis;
        try
        {
            analysis = _analyzer.Analyze(Display);
        }
        catch (NotImplementedException ex)
        {
            // Scaffold only: remove once A-01…A-03 are merged.
            ErrorMessage = $"Neimplementat încă: {ex.Message}";
            return;
        }

        if (analysis.Error is { } error)
        {
            ErrorMessage = error.Message;
            return;
        }

        var result = analysis.Evaluation!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        History.Insert(0, new HistoryEntry(Display, result));
        while (History.Count > HistorySize)
        {
            History.RemoveAt(History.Count - 1);
        }

        LastTree = analysis.Tree;
        Display = result;
    }

    [RelayCommand]
    private void Reload(HistoryEntry entry)
    {
        ErrorMessage = null;
        Display = entry.Expression;
    }
}
