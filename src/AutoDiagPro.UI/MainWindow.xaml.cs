// File: AutoDiagPro.UI/MainWindow.xaml.cs

using System.Windows;
using AutoDiagPro.UI.ViewModels;

namespace AutoDiagPro.UI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : System.Windows.Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}