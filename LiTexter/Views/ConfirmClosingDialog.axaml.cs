using Avalonia.Controls;

namespace LiTexter.Views;

public partial class ConfirmCloseDialog : Window
{
    public enum Result
    {
        Save,
        DontSave,
        Cancel
    }

    public ConfirmCloseDialog(string message)
    {
        InitializeComponent();
        MessageText.Text = message;

        SaveButton.Click += (_, _) => Close(Result.Save);
        DontSaveButton.Click += (_, _) => Close(Result.DontSave);
        CancelButton.Click += (_, _) => Close(Result.Cancel);
    }
}   