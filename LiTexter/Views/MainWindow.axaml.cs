using System;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using LiTexter.ViewModels;

namespace LiTexter.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private bool _allowClose = false;
    private string? _initialFilePath;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel(this);
        DataContext = _viewModel;
        EditorTextBox.TextChanged += OnEditorTextChanged;
        EditorTextBox.GotFocus += OnEditorFocusChanged;
        EditorTextBox.LostFocus += OnEditorFocusChanged;
        Closing += OnWindowClosing;
    }

    public void SetInitialFile(string path)
    {
        _initialFilePath = path;
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        if (_initialFilePath is not null)
            await _viewModel.OpenFileFromPath(_initialFilePath);
    }
    
    private void OnEditorTextChanged(object sender, Avalonia.Controls.TextChangedEventArgs e)
    {
        UpdateStatusBar();
    }

    private void OnEditorFocusChanged(object sender, RoutedEventArgs e)
    {
        UpdateStatusBar();
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        bool isCtrl = e.KeyModifiers.HasFlag(KeyModifiers.Control);
        bool isShift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);

        if (isCtrl)
        {
            switch (e.Key)
            {
                case Key.N:
                    _viewModel.NewFileCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.O:
                    _viewModel.OpenFileCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.S when !isShift:
                    _viewModel.SaveFileCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.S when isCtrl:
                    _viewModel.SaveFileAsCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.E:
                    _viewModel.ShowInFileExplorerCommand.Execute(null);
                    e.Handled = true;
                    break;
            }
        }
    }
    private void OnCutClick(object sender, RoutedEventArgs e)
    {
        EditorTextBox.Cut();
    }

    private void OnCopyClick(object sender, RoutedEventArgs e)
    {
        EditorTextBox.Copy();
    }

    private void OnPasteClick(object sender, RoutedEventArgs e)
    {
        EditorTextBox.Paste();
    }
    
    private void UpdateStatusBar()
    {
        var text = EditorTextBox.Text ?? "";
        var caretIndex = EditorTextBox.CaretIndex;
        var charCount = text.Length;
        var (line, column) = GetLineAndColumn(text, caretIndex);
        
        StatusText.Text = $"Line: {line}, Kol {column} | Characters: {charCount}";
    }

    private (int Line, int Column) GetLineAndColumn(string text, int caretIndex)
    {
        if (string.IsNullOrEmpty(text) || caretIndex < 0)
            return (1, 1);

        caretIndex = Math.Min(caretIndex, text.Length);

        var textUpToCaret = text.Substring(0, caretIndex);
        var lines = textUpToCaret.Split('\n');

        int currentLine = lines.Length;
        int currentColumn;

        if (lines.Length == 0)
        {
            currentColumn = 1;
        }
        else
        {
            var lastLine = lines[lines.Length - 1];
            currentColumn = lastLine.Length + 1;
        }

        return (currentLine, currentColumn);
    }
    
    private void OnFontFamilySelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox cb && cb.SelectedItem is string familyName)
        {
            _viewModel.FontFamily = new FontFamily(familyName);
        }
    }
    
    private async void OnWindowClosing(object? sender, WindowClosingEventArgs e)
    {
        if (_allowClose)
            return;

        if (!_viewModel.IsModified)
        {
            _allowClose = true;
            Close();
            return;
        }

        e.Cancel = true;

        var fileName = _viewModel.CurrentFileName.Replace("*", "");
        if (fileName == "Untitled")
            fileName = "untitled";

        var dialog = new ConfirmCloseDialog(
            $"Save changes in '{fileName}' before closing?");

        var result = await dialog.ShowDialog<ConfirmCloseDialog.Result>(this);

        switch (result)
        {
            case ConfirmCloseDialog.Result.Save:
                await _viewModel.SaveFileAsync();
                _allowClose = true;
                Close();
                break;
            case ConfirmCloseDialog.Result.DontSave:
                _allowClose = true;
                Close();
                break;
            case ConfirmCloseDialog.Result.Cancel:
                break;
        }
    }
}