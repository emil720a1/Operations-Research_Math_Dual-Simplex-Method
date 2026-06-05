using System.Windows;
using DualSimplexWpf.ViewModels;

namespace DualSimplexWpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}