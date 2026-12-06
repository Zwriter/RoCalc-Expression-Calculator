namespace Expr.App.ViewModels;

/// <summary>One line of the pocket calculator's history.</summary>
public sealed record HistoryEntry(string Expression, string Result)
{
    public string Display => $"{Expression} = {Result}";
}
