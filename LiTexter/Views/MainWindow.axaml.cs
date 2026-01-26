using Avalonia.Controls;
using Avalonia.Input;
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
}