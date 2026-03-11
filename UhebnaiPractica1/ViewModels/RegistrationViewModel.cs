using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Linq;
using UhebnaiPractica1.Models;

namespace UhebnaiPractica1.ViewModels
{
    public partial class RegistrationViewModel : ViewModelBase
    {
        private GusenkovContext gusenkovContext = new GusenkovContext();

        [ObservableProperty] private string? loginPage = "";
        [ObservableProperty] private string? passwordPage = "";
        [ObservableProperty] private string? emailCode = "";
        [ObservableProperty] private int? emailCodeRandom = null;
        [ObservableProperty] private string? franchaizyCode = "";
        [ObservableProperty] private string? franchaizyRandomCode = "";
        [ObservableProperty] private string? errorMessage = "";
        [ObservableProperty] private bool visibleEmailCode = false;
        [ObservableProperty] private bool visibleFranchaizyCode = false;

        public RegistrationViewModel()
        {
            Random rnd = new Random();
            EmailCodeRandom = rnd.Next(100000, 999999);

            string symbols = "ASDFGHJKL";
            char firstSymbol = symbols[rnd.Next(symbols.Length)];
            char secondSymbol = symbols[rnd.Next(symbols.Length)];
            int firstNumbers = rnd.Next(1000, 9999);
            int secondNumbers = rnd.Next(10, 99);
            FranchaizyRandomCode = $"{firstSymbol}{firstNumbers}{secondSymbol}{secondNumbers}";
        }

        [RelayCommand]
        private void GetEmailCode()
        {
            ErrorMessage = "";

            var user = gusenkovContext.Users.FirstOrDefault(x => x.Email == LoginPage);
            if (user != null)
            {
                ErrorMessage = "Пользователь с такой почтой уже существует";
            }
            else if (string.IsNullOrWhiteSpace(PasswordPage) || PasswordPage.Length < 8)
            {
                ErrorMessage = "Пароль должен быть минимум 8 символов";
            }
            else
            {
                VisibleEmailCode = true;
            }
        }

        [RelayCommand]
        private void GetFranchaizyCode()
        {
            if (EmailCode == EmailCodeRandom?.ToString())
            {
                VisibleFranchaizyCode = true;
            }
            else
            {
                ErrorMessage = "Неверный код подтверждения";
            }
        }

        [RelayCommand]
        private void Registration()
        {
            ErrorMessage = "";

            if (FranchaizyCode != FranchaizyRandomCode)
            {
                ErrorMessage = "Неверный код франчайзи";
                return;
            }

            if (string.IsNullOrWhiteSpace(LoginPage) || string.IsNullOrWhiteSpace(PasswordPage))
            {
                ErrorMessage = "Заполните все поля";
                return;
            }

            // Проверка уникальности email
            var existingUser = gusenkovContext.Users.FirstOrDefault(x => x.Email == LoginPage);
            if (existingUser != null)
            {
                ErrorMessage = "Пользователь с такой почтой уже существует";
                return;
            }

            try
            {
                var user = new User
                {
                    UsersId = Guid.NewGuid().ToString(),
                    Name = LoginPage,
                    FullName = LoginPage,
                    Email = LoginPage,
                    Password = PasswordPage,
                    IsEngineer = 0,
                    IsManager = 0,
                    IsOperator = 0,
                    RoleId = 2
                };

                gusenkovContext.Users.Add(user);
                gusenkovContext.SaveChanges();

                MainWindowViewModel.Instance.PageSwither = new LoginViewModel();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Ошибка регистрации: " + ex.Message;
            }
        }

        [RelayCommand]
        private void NavigateLogin()
        {
            MainWindowViewModel.Instance.PageSwither = new LoginViewModel();
        }
    }
}