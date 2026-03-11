using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using UhebnaiPractica1.ViewModels;

namespace UhebnaiPractica1.Views;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
        DataContext = new LoginViewModel();
    }
}