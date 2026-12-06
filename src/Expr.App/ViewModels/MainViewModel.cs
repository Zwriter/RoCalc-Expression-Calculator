namespace Expr.App.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;

public sealed partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private int _selectedTabIndex;

    public MainViewModel(ExplorerViewModel explorer, PocketCalculatorViewModel pocket)
    {
        Explorer = explorer;
        Pocket = pocket;
    }

    /// <summary>The teaching calculator: tokens, derivation tree, derivation table.</summary>
    public ExplorerViewModel Explorer { get; }

    /// <summary>The pocket calculator (specification §4).</summary>
    public PocketCalculatorViewModel Pocket { get; }
}
