using Avalonia.Controls;
using Avalonia.Interactivity;
using LiTexter.ViewModels;

namespace LiTexter.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}