namespace Expr.App.ViewModels;

using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Expr.Core;
using Expr.Core.Lexing;
using Expr.Core.Parsing;

/// <summary>
/// The teaching calculator screen. Owner: C (tasks C-02…C-06).
/// Next: derivation table (SN-04), step by step (SN-05), AST toggle (SN-06), ambiguous mode (AM-01).
/// </summary>
public sealed partial class ExplorerViewModel : ObservableObject
{
    private readonly ExpressionAnalyzer _analyzer;

    [ObservableProperty]
    private string _expression = "2 + 3 * 4";

    [ObservableProperty]
    private ParseNode? _tree;

    [ObservableProperty]
    private string _resultText = string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    /// <summary>1-based position to mark with ^ under the input (SN-02), or null.</summary>
    [ObservableProperty]
    private int? _errorPosition;

    public ExplorerViewModel(ExpressionAnalyzer analyzer)
    {
        _analyzer = analyzer;
    }

    /// <summary>The token panel (LX-04): one line per token, e.g. "NUMĂR  2  (poz. 1)".</summary>
    public ObservableCollection<string> Tokens { get; } = [];

    [RelayCommand]
    private void Analyze()
    {
        Tokens.Clear();
        Tree = null;
        ResultText = string.Empty;
        ErrorMessage = null;
        ErrorPosition = null;

        ExpressionAnalysis analysis;
        try
        {
            analysis = _analyzer.Analyze(Expression);
        }
        catch (NotImplementedException ex)
        {
            // Scaffold only: remove once A-01…A-03 are merged.
            ErrorMessage = $"Neimplementat încă: {ex.Message}";
            return;
        }

        foreach (var token in analysis.Tokens ?? Array.Empty<Token>())
        {
            Tokens.Add($"{TokenNames.Of(token.Kind),-14} {token.Text,-6} (poz. {token.Position})");
        }

        Tree = analysis.Tree;
        if (analysis.Error is { } error)
        {
            ErrorMessage = error.Message;
            ErrorPosition = error.Position;
            return;
        }

        ResultText = $"= {analysis.Evaluation!.Value}";
    }
}
