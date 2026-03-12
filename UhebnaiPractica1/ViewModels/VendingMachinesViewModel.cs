using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using UhebnaiPractica1.Models;
using System.Windows;

namespace UhebnaiPractica1.ViewModels
{
    public partial class VendingMachinesViewModel : ViewModelBase
    {
        private GusenkovContext db = new GusenkovContext();

        private List<VendingMachine> allMachines = new();

        public ObservableCollection<VendingMachine> Machines { get; set; } = new();

        public int[] PageSizes => new[] { 5, 10, 25, 50 };

        [ObservableProperty]
        private int selectedPageSize = 10;

        [ObservableProperty]
        private string? filterText;

        [ObservableProperty]
        private bool isTileView;

        [ObservableProperty]
        private bool isTableView = true;

        [ObservableProperty]
        private int currentPage = 1;

        partial void OnCurrentPageChanged(int value)
        {
            ApplyFilter();
        }

        [ObservableProperty]
        private int totalCount;

        public string RecordsInfo =>
            $"Показано {Math.Min(CurrentPage * SelectedPageSize, TotalCount)} из {TotalCount}";
    

        public int TotalPages =>
            (int)Math.Ceiling((double)TotalCount / SelectedPageSize);

        public VendingMachinesViewModel()
        {
            LoadMachines();
        }

        partial void OnFilterTextChanged(string? value)
        {
            CurrentPage = 1;
            ApplyFilter();
        }


        partial void OnSelectedPageSizeChanged(int value)
        {
            CurrentPage = 1;
            ApplyFilter();
            OnPropertyChanged(nameof(RecordsInfo));
        }


        public void LoadMachines()
        {
            allMachines = db.VendingMachines
                .Include(x => x.Model)
                .Include(x => x.Company)
                .ToList();

            ApplyFilter(); // ОБЯЗАТЕЛЬНО
        }

        private void ApplyFilter()
        {
            var query = allMachines.AsQueryable();

            if (!string.IsNullOrWhiteSpace(FilterText))
                query = query.Where(x => x.Name.Contains(FilterText));

            var filteredList = query.ToList();

            TotalCount = filteredList.Count;

            var pageData = filteredList
                .Skip((CurrentPage - 1) * SelectedPageSize)
                .Take(SelectedPageSize)
                .ToList();

            Machines.Clear();

            foreach (var item in pageData)
                Machines.Add(item);

            OnPropertyChanged(nameof(RecordsInfo));
            OnPropertyChanged(nameof(TotalPages));
        }

        [RelayCommand]
        private void NextPage()
        {
            if (CurrentPage < TotalPages)
                CurrentPage++;
        }

        [RelayCommand]
        private void PreviousPage()
        {
            if (CurrentPage > 1)
                CurrentPage--;
        }

        [RelayCommand]
        private void DeleteMachine(VendingMachine machine)
        {
            if (machine == null)
                return;

            // простое подтверждение
            if (machine.Name.EndsWith("(удалить?)"))
            {
                db.VendingMachines.Remove(machine);
                db.SaveChanges();

                allMachines.Remove(machine);

                ApplyFilter();
            }
            else
            {
                machine.Name += " (удалить?)";
                ApplyFilter();
            }
        }

    }
}