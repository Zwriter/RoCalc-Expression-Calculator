namespace Expr.App;

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Expr.App.ViewModels;
using Expr.Core;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Objects are composed by hand here; no DI container (constitution, Architecture).
            var analyzer = new ExpressionAnalyzer();
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(new ExplorerViewModel(analyzer), new PocketCalculatorViewModel(analyzer)),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
