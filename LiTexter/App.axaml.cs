using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Themes.Fluent;
using LiTexter.Views;

namespace LiTexter;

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
            Application.Current?.Styles.Add(new FluentTheme());

            var mainWindow = new MainWindow();

            if (desktop.Args is { Length: > 0 })
                mainWindow.SetInitialFile(desktop.Args[0]);

            desktop.MainWindow = mainWindow;
        }
        base.OnFrameworkInitializationCompleted();
    }
}