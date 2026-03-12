using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows.Input;
using UhebnaiPractica1.Models;

namespace UhebnaiPractica1.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        private GusenkovContext gusenkovContext = new GusenkovContext();

        [ObservableProperty]
        private string? loginPage = "";

        [ObservableProperty]
        private string? passwordPage = "";

        [ObservableProperty]
        private string? errorMessage = "";

        [RelayCommand]
        private void Login()
        {
            try
            {
                var user = gusenkovContext.Users
                    .Include(x => x.Role)
                    .FirstOrDefault(x => x.Email == LoginPage && x.Password == PasswordPage);

                if (user != null)
                {
                    MainWindowViewModel.Instance.LoginUser = user;
                    MainWindowViewModel.Instance.PageSwither = new MainViewModel(user);
                }
                else
                {
                    ErrorMessage = "Неверный логин или пароль";
                }
            }
            catch
            {
                ErrorMessage = "Неизвестная ошибка";
            }
        }

        [RelayCommand]
        private void NavigateRegistration()
        {
            MainWindowViewModel.Instance.PageSwither = new RegistrationViewModel();
        }

        private bool _showPassword;

        public char PasswordChar => _showPassword ? '\0' : '*';

        public ICommand TogglePasswordCommand { get; }

        public LoginViewModel()
        {
            TogglePasswordCommand = new RelayCommand(TogglePassword);
        }

        private void TogglePassword()
        {
            _showPassword = !_showPassword;
            OnPropertyChanged(nameof(PasswordChar));
        }
    }
}