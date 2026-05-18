using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Mime;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiTexter.Views;

namespace LiTexter.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly Window _window;
    private readonly Stack<string> _undoStack = new();
    private readonly Stack<string> _redoStack = new();
    private bool _isUndoingOrRedoing;

    public MainViewModel(Window window)
    {
        _window = window;
    }
    [ObservableProperty]
    private string? _currentFilePath;
    [ObservableProperty]
    private string _documentText = "";
    [ObservableProperty]
    private string _currentFileName = "Untitled";
    [ObservableProperty]
    private bool _isModified = false;
    [ObservableProperty]
    private bool _wordWrapEnabled = false;
    [ObservableProperty]
    private bool _spellCheckEnabled = false;
    [ObservableProperty]
    private bool _isSettingsPanelVisible = true;
    [ObservableProperty]
    private int _fontSize = 14;
    [ObservableProperty]
    private string _fontFamilyName = "Monospace";
    [ObservableProperty]
    private FontFamily _fontFamily = new FontFamily("Monospace");
    [ObservableProperty]
    private string _selectedTheme = "Dark";
    
    partial void OnDocumentTextChanged(string value)
    {
        if (_isUndoingOrRedoing)
            return;

        if (CurrentFilePath is not null || !string.IsNullOrEmpty(DocumentText))
        {
            _undoStack.Push(value);
            _redoStack.Clear();
            IsModified = true;
        }
    }

    [RelayCommand]
    private async Task OpenFile()
    {
        var topLevel = TopLevel.GetTopLevel(_window);
        if (topLevel?.StorageProvider is null)
            return;

        var filePickerOpenOptions = new FilePickerOpenOptions
        {
            Title = "Open Text File",
            FileTypeFilter = new[]
            {
                new FilePickerFileType("All files") {Patterns = ["*"]},
                new FilePickerFileType("Text files") {Patterns = [".txt"]}
            }
        };

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(filePickerOpenOptions);
        if (files.Count == 0) return;

        var file = files[0];
        CurrentFilePath = file.Path.LocalPath;
        CurrentFileName = Path.GetFileName(CurrentFilePath);
        var content = await File.ReadAllTextAsync(CurrentFilePath);
        DocumentText = content;
        IsModified = false;
        Console.WriteLine($"[OPEN] CurrentFilePath = {CurrentFilePath}"); //test
    }
    
    [RelayCommand]
    private async Task SaveFile()
    {
        Console.WriteLine($"[SAVE] CurrentFilePath = {CurrentFilePath}"); //test
        if (CurrentFilePath is not null)
        {
            await File.WriteAllTextAsync(CurrentFilePath, DocumentText);
            IsModified = false; 
            Console.WriteLine($"[SAVE] Saved to: {CurrentFilePath}"); //test
        }
        else
        {
            await SaveFileAs();
        }
    }

    [RelayCommand]
    private async Task SaveFileAs()
    {
        var topLevel = TopLevel.GetTopLevel(_window);
        if (topLevel?.StorageProvider is null)
            return;

        var filePickerSaveOptions = new FilePickerSaveOptions
        {
            Title = "Save file",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("All files") {Patterns = ["*"]},
                new FilePickerFileType("Text files") { Patterns = [".txt"] }
            },
            ShowOverwritePrompt = true
        };

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(filePickerSaveOptions);
        if (file is null) return;

        CurrentFilePath = file.Path.LocalPath;
        CurrentFileName = Path.GetFileName(CurrentFilePath);
        await File.WriteAllTextAsync(CurrentFilePath, DocumentText);
        IsModified = false;
        
        Console.WriteLine($"[SAVE AS] Saved as: {CurrentFilePath}"); //test
    }
    
    [RelayCommand]
    private void ShowInFileExplorer()
    {
        if (CurrentFilePath is null) return;

        var folder = Path.GetDirectoryName(CurrentFilePath);
        if (Directory.Exists(folder))
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "xdg-open",
                    Arguments = $"\"{folder}\"",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"The directory cannot be opened: {ex.Message}");
            }
        }
    }

    [RelayCommand]
    private void NewFile()
    {
        DocumentText = "";
        CurrentFilePath = null;
        CurrentFileName = "Untitled";
        IsModified = false;
    }
    
    [RelayCommand]
    private void Undo()
    {
        if (_undoStack.Count == 0) return;

        _isUndoingOrRedoing = true;
        var current = DocumentText;
        var previous = _undoStack.Pop();

        _redoStack.Push(current);
        DocumentText = previous;
        _isUndoingOrRedoing = false;

        IsModified = CurrentFilePath != null;
    }

    [RelayCommand]
    private void Redo()
    {
        if (_redoStack.Count == 0) return;

        _isUndoingOrRedoing = true;
        var next = _redoStack.Pop();

        _undoStack.Push(DocumentText);
        DocumentText = next;
        _isUndoingOrRedoing = false;

        IsModified = CurrentFilePath != null;
    }
    
    [RelayCommand]
    private void ToggleSettingsPanel()
    {
        IsSettingsPanelVisible = !IsSettingsPanelVisible;
    }
    
    [RelayCommand]
    private void DebugInfo()
    {
        Console.WriteLine($"[DEBUG] DocumentText length: {DocumentText?.Length ?? 0}");
        Console.WriteLine($"[DEBUG] CurrentFilePath: {CurrentFilePath ?? "(null)"}");
    }
    
    public async Task SaveFileAsync()
    {
        if (CurrentFilePath is not null)
        {
            await File.WriteAllTextAsync(CurrentFilePath, DocumentText);
            IsModified = false;
        }
        else
        {
            await SaveFileAs();
        }
    }

    public async Task OpenFileFromPath(string path)
    {
        if (!File.Exists(path)) return;

        CurrentFilePath = path;
        CurrentFileName = Path.GetFileName(path);
        var content = await File.ReadAllTextAsync(path);

        _isUndoingOrRedoing = true;
        DocumentText = content;
        _isUndoingOrRedoing = false;

        _undoStack.Clear();
        _redoStack.Clear();
        IsModified = false;
    }
    
    [RelayCommand]
    private void OpenSettings(Window owner)
    {
        var settingsVm = new SettingsViewModel(this);
        var settingsWindow = new SettingsWindow(settingsVm);
        settingsWindow.Show(_window);
    }
    
    partial void OnFontFamilyNameChanged(string value)
    {
        FontFamily = new FontFamily(value);
    }
    
    public ObservableCollection<int> FontSizeOptions { get; } = new()
    {
        8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 32
    };
    
    private void SetTheme(string themeName)
    {
        var app = Application.Current;
        if (app is null) return;

        app.RequestedThemeVariant = themeName switch
        {
            "Dark" => ThemeVariant.Dark,
            "Ligth" => ThemeVariant.Light,
            _ => ThemeVariant.Default
        };
    }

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

    [RelayCommand]
    private void CloseApp()
    {
        _window.Close();
    }
}