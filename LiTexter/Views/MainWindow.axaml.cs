using System;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using LiTexter.ViewModels;

namespace LiTexter.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel(this);
        DataContext = new MainViewModel(this);
        EditorTextBox.TextChanged += OnEditorTextChanged;
        EditorTextBox.GotFocus += OnEditorFocusChanged;
        EditorTextBox.LostFocus += OnEditorFocusChanged;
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
                case Key.S:
                    _viewModel.SaveFileCommand.Execute(null);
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
        
        StatusText.Text = $"Wiersz {line}, Kol {column} | Liczba Znaków: {charCount}";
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
}