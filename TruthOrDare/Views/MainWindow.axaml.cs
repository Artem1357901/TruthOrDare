using Avalonia.Controls;
using TruthOrDare.ViewModels;

namespace TruthOrDare.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}