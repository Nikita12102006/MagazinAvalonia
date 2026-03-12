using CommunityToolkit.Mvvm.ComponentModel;
using UhebnaiPractica1.Models;

namespace UhebnaiPractica1.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        ViewModelBase? pageSwither = new LoginViewModel();

        [ObservableProperty]
        User? loginUser = null;

        public static MainWindowViewModel? Instance { get; set; }

        public MainWindowViewModel()
        {
            Instance = this;
            PageSwither = new LoginViewModel();
        }
    }
}
