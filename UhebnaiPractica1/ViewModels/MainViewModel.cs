using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UhebnaiPractica1.Models;

namespace UhebnaiPractica1.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        [ObservableProperty]
        private User? currentUser;

        // Добавьте эти свойства в начало класса MainViewModel
        [ObservableProperty]
        private List<VendingMachine> vendingMachines = new();

        [ObservableProperty]
        private double workingMachinesPercentage;

        [ObservableProperty]
        private int totalMachines;

        [ObservableProperty]
        private int workingMachines;

        [ObservableProperty]
        private int nonWorkingMachines;


        public MainViewModel(User user)
        {
            currentUser = user;
        }

        public Bitmap? UserImage
        {
            get
            {
                try
                {
                    if (string.IsNullOrEmpty(CurrentUser.Image))
                        return null;

                    var base64 = CurrentUser.Image;

                    if (base64.Contains(","))
                        base64 = base64.Split(',')[1];

                    byte[] bytes = Convert.FromBase64String(base64);

                    using var ms = new MemoryStream(bytes);
                    return new Bitmap(ms);
                }
                catch
                {
                    return null;
                }
            }
        }

        [RelayCommand]
        private void NavigateVendingMachines()
        {
            MainWindowViewModel.Instance.PageSwither =
                new VendingMachinesViewModel();
        }

        [RelayCommand]
        private void NavigateCompanies()
        {
            MainWindowViewModel.Instance.PageSwither =
                new CompaniesViewModel();
        }
    }
}
