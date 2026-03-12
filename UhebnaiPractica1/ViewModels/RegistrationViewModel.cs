using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Linq;
using System.Text.RegularExpressions;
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
        [ObservableProperty] private string? captchaExpression = "";
        [ObservableProperty] private string? captchaAnswer = "";
        private int captchaResult;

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
            GenerateCaptcha();
        }

        [RelayCommand]
        private void GetEmailCode()
        {
            if (!ValidateEmailAndPassword())
            {
                return; // останавливаем регистрацию, если валидация не пройдена
            }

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
            if (!ValidateEmailAndPassword())
            {
                return; // останавливаем регистрацию, если валидация не пройдена
            }
            if (EmailCode == EmailCodeRandom?.ToString())
            {
                VisibleFranchaizyCode = true;
            }
            else
            {
                ErrorMessage = "Неверный код подтверждения";
            }
        }

        private bool ValidateEmailAndPassword()
        {
            // Проверка email
            if (string.IsNullOrWhiteSpace(LoginPage) ||
                !Regex.IsMatch(LoginPage,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) // проверка на наличие @ и домена
            {
                ErrorMessage = "Введите корректный email";
                return false;
            }

            // Проверка пароля
            if (string.IsNullOrWhiteSpace(PasswordPage))
            {
                ErrorMessage = "Пароль не может быть пустым";
                return false;
            }

            // Пароль минимум 8 символов, хотя бы одна цифра, хотя бы одна буква, хотя бы один спецсимвол
            if (!Regex.IsMatch(PasswordPage,
                @"^(?=.*[a-zA-Z])(?=.*[0-9])(?=.*[!@#$%^&*()_+=\-{}\[\]|:;""'<>,.?/~`]).{8,}$"))
            {
                ErrorMessage = "Пароль должен быть минимум 8 символов и содержать буквы, цифры и спецсимволы";
                return false;
            }

            ErrorMessage = string.Empty;
            return true;
        }

        [RelayCommand]
        private void Registration()
        {
            if (!ValidateEmailAndPassword())
            {
                return; // останавливаем регистрацию, если валидация не пройдена
            }
            if (CaptchaAnswer != captchaResult.ToString())
            {
                ErrorMessage = "Неверная CAPTCHA";
                GenerateCaptcha();
                return;
            }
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

        private void GenerateCaptcha()
        {
            Random rnd = new Random();

            int a = rnd.Next(1, 10);
            int b = rnd.Next(1, 10);
            int c = rnd.Next(1, 10);
            int d = rnd.Next(1, 10);

            string[] ops = { "+", "-", "*" };

            string op1 = ops[rnd.Next(ops.Length)];
            string op2 = ops[rnd.Next(ops.Length)];
            string op3 = ops[rnd.Next(ops.Length)];

            string expression = $"{a} {op1} {b} {op2} {c} {op3} {d}";

            CaptchaExpression = expression + " = ?";

            var table = new System.Data.DataTable();
            captchaResult = Convert.ToInt32(table.Compute(expression, ""));
        }

        [ObservableProperty]
        private bool visibleCaptcha = false;

        [RelayCommand]
        private void GetCaptcha()
        {
            GenerateCaptcha();
            VisibleCaptcha = true;
        }

    }
}