using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia;
using Avalonia.Media;

namespace LiTexter.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly MainViewModel _mainViewModel;

    public SettingsViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
        LoadFromMain();
    }

    [ObservableProperty]
    private string _selectedTheme = "Ciemny";

    [ObservableProperty]
    private string _selectedFontFamily = "Monospace";

    [ObservableProperty]
    private int _fontSize = 12;

    public ObservableCollection<string> ThemeOptions { get; } = new() { "Jasny", "Ciemny" };
    public ObservableCollection<string> FontFamilyOptions { get; } = new()
    {
        "Adwaita Sans",
        "Caladea",
        "Comfortaa",
        "Latin Modern Mono Ligth",
        "Monospace",
        "Nimbus Roman",
        "Symbola",
        "Z003"
    };

    public ObservableCollection<int> FontSizeOptions { get; } = new()
    {
        8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 32
    };

    private void LoadFromMain()
    {
        SelectedTheme = _mainViewModel.SelectedTheme;
        SelectedFontFamily = _mainViewModel.FontFamilyName;
        FontSize = _mainViewModel.FontSize;
    }

    partial void OnSelectedThemeChanged(string value)
    {
        _mainViewModel.SelectedTheme = value;
    }

    partial void OnSelectedFontFamilyChanged(string value)
    {
        _mainViewModel.FontFamily = new FontFamily(value);
    }

    partial void OnFontSizeChanged(int value)
    {
        _mainViewModel.FontSize = value;
    }
}