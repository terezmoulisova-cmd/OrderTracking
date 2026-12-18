using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows;
using DataEntity;
using Microsoft.EntityFrameworkCore;

namespace OrderTracking.Wpf.ViewModels;

public class ProductsViewModel : ViewModelBase
{
    public ObservableCollection<Product> Products { get; } = new();
    public IEnumerable<Unit> Units { get; } = Enum.GetValues<Unit>();

    public Product? SelectedProduct { get; set; }
    public string Name { get; set; } = "";
    public Unit SelectedUnit { get; set; } = Unit.ks;
    public string Error { get; set; } = "";

    public RelayCommand AddCommand { get; }
    public RelayCommand UpdateCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand NewCommand { get; }

    public ProductsViewModel()
    {
        AddCommand = new RelayCommand(Add);
        UpdateCommand = new RelayCommand(Update, () => SelectedProduct != null);
        DeleteCommand = new RelayCommand(Delete, () => SelectedProduct != null);
        NewCommand = new RelayCommand(ClearForm);
        Load();
    }

    private void OnSelectedProductChanged()
    {
        if (SelectedProduct != null)
        {
            Name = SelectedProduct.Name;
            SelectedUnit = SelectedProduct.Unit;
            Error = "";
        }
    }

    private void Load()
    {
        using var db = new AppDbContext();
        Products.Clear();
        foreach (var p in db.Products.OrderBy(p => p.Name))
            Products.Add(p);
    }

    private void ClearForm()
    {
        SelectedProduct = null;
        Name = "";
        SelectedUnit = Unit.ks;
        Error = "";
    }

    private bool TryValidate(Product p)
    {
        var results = new List<ValidationResult>();
        bool ok = Validator.TryValidateObject(p, new ValidationContext(p), results, true);
        Error = ok ? "" : string.Join(Environment.NewLine, results.Select(r => r.ErrorMessage));
        return ok;
    }

    private void Add()
    {
        var p = new Product { Name = Name.Trim(), Unit = SelectedUnit };
        if (!TryValidate(p)) return;

        using var db = new AppDbContext();
        db.Products.Add(p);
        db.SaveChanges();

        Load();
        ClearForm();
    }

    private void Update()
    {
        if (SelectedProduct == null) return;

        var candidate = new Product { Id = SelectedProduct.Id, Name = Name.Trim(), Unit = SelectedUnit };
        if (!TryValidate(candidate)) return;

        using var db = new AppDbContext();
        var p = db.Products.Find(SelectedProduct.Id);
        if (p == null)
        {
            Error = "Zboží už neexistuje.";
            return;
        }
        p.Name = candidate.Name;
        p.Unit = candidate.Unit;
        db.SaveChanges();

        Load();
        ClearForm();
    }

    private void Delete()
    {
        if (SelectedProduct == null) return;

        var answer = MessageBox.Show($"Opravdu smazat zboží {SelectedProduct.Name}?",
            "Potvrzení", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        try
        {
            using var db = new AppDbContext();
            var p = db.Products.Find(SelectedProduct.Id);
            if (p != null)
            {
                db.Products.Remove(p);
                db.SaveChanges();
            }
        }
        catch (DbUpdateException)
        {
            Error = "Zboží nelze smazat, protože je v objednávkách.";
            return;
        }

        Load();
        ClearForm();
    }
}