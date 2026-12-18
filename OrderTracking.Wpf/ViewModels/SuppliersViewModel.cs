using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows;
using DataEntity;
using Microsoft.EntityFrameworkCore;

namespace OrderTracking.Wpf.ViewModels;

public class SuppliersViewModel : ViewModelBase
{
    public ObservableCollection<Supplier> Suppliers { get; } = new();

    public Supplier? SelectedSupplier { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Error { get; set; } = "";

    public RelayCommand AddCommand { get; }
    public RelayCommand UpdateCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand NewCommand { get; }

    public SuppliersViewModel()
    {
        AddCommand = new RelayCommand(Add);
        UpdateCommand = new RelayCommand(Update, () => SelectedSupplier != null);
        DeleteCommand = new RelayCommand(Delete, () => SelectedSupplier != null);
        NewCommand = new RelayCommand(ClearForm);
        Load();
    }

    // Fody zavolá tuto metodu automaticky po každé změně SelectedSupplier
    private void OnSelectedSupplierChanged()
    {
        if (SelectedSupplier != null)
        {
            Name = SelectedSupplier.Name;
            Address = SelectedSupplier.Address;
            Error = "";
        }
    }

    private void Load()
    {
        using var db = new AppDbContext();
        Suppliers.Clear();
        foreach (var s in db.Suppliers.OrderBy(s => s.Name))
            Suppliers.Add(s);
    }

    private void ClearForm()
    {
        SelectedSupplier = null;
        Name = "";
        Address = "";
        Error = "";
    }

    private bool TryValidate(Supplier s)
    {
        var results = new List<ValidationResult>();
        bool ok = Validator.TryValidateObject(s, new ValidationContext(s), results, true);
        Error = ok ? "" : string.Join(Environment.NewLine, results.Select(r => r.ErrorMessage));
        return ok;
    }

    private void Add()
    {
        var s = new Supplier { Name = Name.Trim(), Address = Address.Trim() };
        if (!TryValidate(s)) return;

        using var db = new AppDbContext();
        db.Suppliers.Add(s);
        db.SaveChanges();

        Load();
        ClearForm();
    }

    private void Update()
    {
        if (SelectedSupplier == null) return;

        var candidate = new Supplier { Id = SelectedSupplier.Id, Name = Name.Trim(), Address = Address.Trim() };
        if (!TryValidate(candidate)) return;

        using var db = new AppDbContext();
        var s = db.Suppliers.Find(SelectedSupplier.Id);
        if (s == null)
        {
            Error = "Dodavatel už neexistuje.";
            return;
        }
        s.Name = candidate.Name;
        s.Address = candidate.Address;
        db.SaveChanges();

        Load();
        ClearForm();
    }

    private void Delete()
    {
        if (SelectedSupplier == null) return;

        var answer = MessageBox.Show($"Opravdu smazat dodavatele {SelectedSupplier.Name}?",
            "Potvrzení", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        try
        {
            using var db = new AppDbContext();
            var s = db.Suppliers.Find(SelectedSupplier.Id);
            if (s != null)
            {
                db.Suppliers.Remove(s);
                db.SaveChanges();
            }
        }
        catch (DbUpdateException)
        {
            Error = "Dodavatele nelze smazat, protože má evidované objednávky.";
            return;
        }

        Load();
        ClearForm();
    }
}