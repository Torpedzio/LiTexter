using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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
    private string? _currentFilePath;
    [ObservableProperty]
    private string _documentText = "";
    [ObservableProperty]
    private string _currentFileName = "Bez tytułu";
    [ObservableProperty]
    private bool _isModified = false;
    [ObservableProperty]
    private bool _wordWrapEnabled = false;
    [ObservableProperty]
    private bool _spellCheckEnabled = false;
    [ObservableProperty]
    private bool _isSettingsPanelVisible = true;
    
    partial void OnDocumentTextChanged(string value)
    {
        if (_isUndoingOrRedoing)
            return;

        if (_currentFilePath is not null || !string.IsNullOrEmpty(DocumentText))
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
            Title = "Otwórz plik tekstowy",
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Pliki tekstowe") { Patterns = new[] { "*.txt" } },
                new FilePickerFileType("Wszystkie pliki") { Patterns = new[] { "*" } }
            }
        };

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(filePickerOpenOptions);
        if (files.Count == 0) return;

        var file = files[0];
        _currentFilePath = file.Path.LocalPath;
        CurrentFileName = Path.GetFileName(_currentFilePath);
        var content = await File.ReadAllTextAsync(_currentFilePath);
        DocumentText = content;
        IsModified = false;
    }
    
    [RelayCommand]
    private async Task SaveFile()
    {
        Console.WriteLine($"[SAVE] _currentFilePath = {_currentFilePath}"); //test
        if (_currentFilePath is not null)
        {
            await File.WriteAllTextAsync(_currentFilePath, DocumentText);
            IsModified = false; 
            Console.WriteLine($"[SAVE] Zapisano do: {_currentFilePath}"); //test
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
            Title = "Zapisz plik",
            DefaultExtension = ".txt",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Pliki tekstowe") { Patterns = new[] { "*.txt" } }
            },
            ShowOverwritePrompt = true
        };

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(filePickerSaveOptions);
        if (file is null) return;

        _currentFilePath = file.Path.LocalPath;
        CurrentFileName = Path.GetFileName(_currentFilePath);
        await File.WriteAllTextAsync(_currentFilePath, DocumentText);
        IsModified = false;
        
        Console.WriteLine($"[SAVE AS] Zapisano jako: {_currentFilePath}"); //test
    }

    [RelayCommand]
    private void NewFile()
    {
        DocumentText = "";
        _currentFilePath = null;
        CurrentFileName = "Bez tytułu";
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

        IsModified = _currentFilePath != null;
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

        IsModified = _currentFilePath != null;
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
        Console.WriteLine($"[DEBUG] _currentFilePath: {_currentFilePath ?? "(null)"}");
    }
    
    public async Task SaveFileAsync()
    {
        if (_currentFilePath is not null)
        {
            await File.WriteAllTextAsync(_currentFilePath, DocumentText);
            IsModified = false;
        }
        else
        {
            await SaveFileAs();
        }
    }

    [RelayCommand]
    private void CloseApp()
    {
        _window.Close();
    }
}