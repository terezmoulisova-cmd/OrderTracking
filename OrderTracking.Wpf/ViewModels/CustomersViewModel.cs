using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows;
using DataEntity;
using Microsoft.EntityFrameworkCore;

namespace OrderTracking.Wpf.ViewModels;

public class CustomersViewModel : ViewModelBase
{
    public ObservableCollection<Customer> Customers { get; } = new();

    public Customer? SelectedCustomer { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Error { get; set; } = "";

    public RelayCommand AddCommand { get; }
    public RelayCommand UpdateCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand NewCommand { get; }

    public CustomersViewModel()
    {
        AddCommand = new RelayCommand(Add);
        UpdateCommand = new RelayCommand(Update, () => SelectedCustomer != null);
        DeleteCommand = new RelayCommand(Delete, () => SelectedCustomer != null);
        NewCommand = new RelayCommand(ClearForm);
        Load();
    }

    private void OnSelectedCustomerChanged()
    {
        if (SelectedCustomer != null)
        {
            Name = SelectedCustomer.Name;
            Address = SelectedCustomer.Address;
            Error = "";
        }
    }

    private void Load()
    {
        using var db = new AppDbContext();
        Customers.Clear();
        foreach (var c in db.Customers.OrderBy(c => c.Name))
            Customers.Add(c);
    }

    private void ClearForm()
    {
        SelectedCustomer = null;
        Name = "";
        Address = "";
        Error = "";
    }

    private bool TryValidate(Customer c)
    {
        var results = new List<ValidationResult>();
        bool ok = Validator.TryValidateObject(c, new ValidationContext(c), results, true);
        Error = ok ? "" : string.Join(Environment.NewLine, results.Select(r => r.ErrorMessage));
        return ok;
    }

    private void Add()
    {
        var c = new Customer { Name = Name.Trim(), Address = Address.Trim() };
        if (!TryValidate(c)) return;

        using var db = new AppDbContext();
        db.Customers.Add(c);
        db.SaveChanges();

        Load();
        ClearForm();
    }

    private void Update()
    {
        if (SelectedCustomer == null) return;

        var candidate = new Customer { Id = SelectedCustomer.Id, Name = Name.Trim(), Address = Address.Trim() };
        if (!TryValidate(candidate)) return;

        using var db = new AppDbContext();
        var c = db.Customers.Find(SelectedCustomer.Id);
        if (c == null)
        {
            Error = "Odběratel už neexistuje.";
            return;
        }
        c.Name = candidate.Name;
        c.Address = candidate.Address;
        db.SaveChanges();

        Load();
        ClearForm();
    }

    private void Delete()
    {
        if (SelectedCustomer == null) return;

        var answer = MessageBox.Show($"Opravdu smazat odběratele {SelectedCustomer.Name}?",
            "Potvrzení", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        try
        {
            using var db = new AppDbContext();
            var c = db.Customers.Find(SelectedCustomer.Id);
            if (c != null)
            {
                db.Customers.Remove(c);
                db.SaveChanges();
            }
        }
        catch (DbUpdateException)
        {
            Error = "Odběratele nelze smazat, protože má evidované objednávky.";
            return;
        }

        Load();
        ClearForm();
    }
}