using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UhebnaiPractica1.Models;

namespace UhebnaiPractica1.ViewModels;

public partial class CompaniesViewModel : ViewModelBase
{
    private GusenkovContext db = new GusenkovContext();

    private List<Company> allCompanies = new();

    public ObservableCollection<Company> Companies { get; set; } = new();

    public int[] PageSizes => new[] { 5, 10, 25, 50 };

    [ObservableProperty]
    private int selectedPageSize = 10;

    [ObservableProperty]
    private string? filterText;

    public int TotalCount { get; set; }

    public string RecordsInfo =>
        $"Показано {Companies.Count} из {TotalCount}";

    public CompaniesViewModel()
    {
        LoadCompanies();
        ApplyFilter();
    }

    partial void OnFilterTextChanged(string? value)
    {
        ApplyFilter();
    }

    partial void OnSelectedPageSizeChanged(int value)
    {
        ApplyFilter();
    }

    private void LoadCompanies()
    {
        allCompanies = db.Companies
            .Include(x => x.VendingMachines)
            .ToList();
    }

    private void ApplyFilter()
    {
        var query = allCompanies.AsQueryable();

        if (!string.IsNullOrWhiteSpace(FilterText))
            query = query.Where(x => x.Name.Contains(FilterText));

        TotalCount = query.Count();

        var result = query
            .Take(SelectedPageSize)
            .ToList();

        Companies.Clear();

        foreach (var item in result)
            Companies.Add(item);

        OnPropertyChanged(nameof(RecordsInfo));
    }

    [RelayCommand]
    private void DeleteCompany(Company company)
    {
        if (company == null)
            return;

        db.Companies.Remove(company);
        db.SaveChanges();

        allCompanies.Remove(company);

        ApplyFilter();
    }
}
