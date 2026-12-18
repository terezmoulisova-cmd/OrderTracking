using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using DataEntity;
using Microsoft.EntityFrameworkCore;

namespace OrderTracking.Wpf.ViewModels;

// Jeden řádek (položka) ve formuláři nové objednávky
public class OrderItemRow : ViewModelBase
{
    private readonly Func<int, string> _unitResolver;

    public OrderItemRow(Func<int, string> unitResolver)
    {
        _unitResolver = unitResolver;
    }

    public int Number { get; set; }
    public int? ProductId { get; set; }
    public string QuantityText { get; set; } = "";
    public string UnitText { get; set; } = "";

    // Fody zavolá tuto metodu po každé změně ProductId
    private void OnProductIdChanged()
    {
        UnitText = ProductId.HasValue ? _unitResolver(ProductId.Value) : "";
    }
}

// Jeden řádek v tabulce existujících objednávek
public class OrderListItem
{
    public int Id { get; init; }
    public string CustomerName { get; init; } = "";
    public string SupplierName { get; init; } = "";
    public DateTime SentDate { get; init; }
    public DateTime RequestedDeliveryDate { get; init; }
    public string ItemsText { get; init; } = "";
}

public class OrdersViewModel : ViewModelBase
{
    public ObservableCollection<Customer> Customers { get; } = new();
    public ObservableCollection<Supplier> Suppliers { get; } = new();
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<OrderItemRow> Items { get; } = new();
    public ObservableCollection<OrderListItem> Orders { get; } = new();

    public int? SelectedCustomerId { get; set; }
    public int? SelectedSupplierId { get; set; }
    public DateTime? SentDate { get; set; } = DateTime.Today;
    public DateTime? RequestedDate { get; set; }
    public string Error { get; set; } = "";

    public RelayCommand AddItemCommand { get; }
    public RelayCommand RemoveItemCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }
    public RelayCommand DeleteOrderCommand { get; }

    public OrdersViewModel()
    {
        AddItemCommand = new RelayCommand(AddItem);
        RemoveItemCommand = new RelayCommand(RemoveItem);
        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(ResetForm);
        DeleteOrderCommand = new RelayCommand(DeleteOrder);

        LoadLookups();
        LoadOrders();
        ResetForm();
    }

    // Zavolá se při přepnutí na záložku, aby se načetly nově přidané
    // odběratele, dodavatele a zboží z ostatních záložek.
    public void Refresh()
    {
        var customerId = SelectedCustomerId;
        var supplierId = SelectedSupplierId;
        var productIds = Items.Select(i => i.ProductId).ToList();

        LoadLookups();
        LoadOrders();

        SelectedCustomerId = customerId;
        SelectedSupplierId = supplierId;
        for (int i = 0; i < Items.Count; i++)
            Items[i].ProductId = productIds[i];
    }

    private string UnitFor(int productId)
        => Products.FirstOrDefault(p => p.Id == productId)?.Unit.ToString() ?? "";

    private void LoadLookups()
    {
        using var db = new AppDbContext();

        Customers.Clear();
        foreach (var c in db.Customers.OrderBy(c => c.Name)) Customers.Add(c);

        Suppliers.Clear();
        foreach (var s in db.Suppliers.OrderBy(s => s.Name)) Suppliers.Add(s);

        Products.Clear();
        foreach (var p in db.Products.OrderBy(p => p.Name)) Products.Add(p);
    }

    private void LoadOrders()
    {
        using var db = new AppDbContext();
        var orders = db.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Supplier)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .OrderByDescending(o => o.Id)
            .ToList();

        Orders.Clear();
        foreach (var o in orders)
        {
            Orders.Add(new OrderListItem
            {
                Id = o.Id,
                CustomerName = o.Customer.Name,
                SupplierName = o.Supplier.Name,
                SentDate = o.SentDate,
                RequestedDeliveryDate = o.RequestedDeliveryDate,
                ItemsText = string.Join(Environment.NewLine,
                    o.Items.OrderBy(i => i.ItemNumber)
                           .Select(i => $"{i.ItemNumber}. {i.Product.Name}: {i.Quantity:0.###} {i.Product.Unit}"))
            });
        }
    }

    private void Renumber()
    {
        for (int i = 0; i < Items.Count; i++)
            Items[i].Number = i + 1;
    }

    private void AddItem()
    {
        Items.Add(new OrderItemRow(UnitFor));
        Renumber();
    }

    private void RemoveItem(object? parameter)
    {
        if (parameter is OrderItemRow row)
        {
            Items.Remove(row);
            Renumber();
        }
    }

    private void ResetForm()
    {
        SelectedCustomerId = null;
        SelectedSupplierId = null;
        SentDate = DateTime.Today;
        RequestedDate = null;
        Items.Clear();
        AddItem();
        Error = "";
    }

    private static bool TryParseQuantity(string text, out decimal value)
    {
        text = text.Trim();
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
            || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }

    private void Save()
    {
        if (SelectedCustomerId == null) { Error = "Vyberte odběratele."; return; }
        if (SelectedSupplierId == null) { Error = "Vyberte dodavatele."; return; }
        if (SentDate == null) { Error = "Zadejte datum odeslání."; return; }
        if (RequestedDate == null) { Error = "Zadejte požadované datum dodání."; return; }
        if (RequestedDate.Value.Date < SentDate.Value.Date)
        {
            Error = "Požadované datum dodání nesmí být dřívější než datum odeslání.";
            return;
        }
        if (Items.Count == 0)
        {
            Error = "Objednávka musí mít alespoň jednu položku.";
            return;
        }

        var order = new Order
        {
            CustomerId = SelectedCustomerId.Value,
            SupplierId = SelectedSupplierId.Value,
            SentDate = SentDate.Value.Date,
            RequestedDeliveryDate = RequestedDate.Value.Date
        };

        var usedProducts = new HashSet<int>();
        foreach (var row in Items)
        {
            if (row.ProductId == null)
            {
                Error = $"Položka {row.Number}: vyberte zboží.";
                return;
            }
            if (!TryParseQuantity(row.QuantityText, out var quantity) || quantity <= 0 || quantity > 1_000_000)
            {
                Error = $"Položka {row.Number}: zadejte počet větší než 0 (nejvýše 1 000 000).";
                return;
            }
            if (!usedProducts.Add(row.ProductId.Value))
            {
                Error = $"Položka {row.Number}: toto zboží už v objednávce je. Jedno zboží smí být v objednávce jen jednou.";
                return;
            }

            order.Items.Add(new OrderItem
            {
                ProductId = row.ProductId.Value,
                ItemNumber = row.Number,
                Quantity = Math.Round(quantity, 3)
            });
        }

        try
        {
            using var db = new AppDbContext();
            db.Orders.Add(order);
            db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            Error = "Objednávku se nepodařilo uložit.";
            return;
        }

        ResetForm();
        LoadOrders();
    }

    private void DeleteOrder(object? parameter)
    {
        if (parameter is not OrderListItem item) return;

        var answer = MessageBox.Show($"Opravdu smazat objednávku č. {item.Id}?",
            "Potvrzení", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        using var db = new AppDbContext();
        var order = db.Orders.Find(item.Id);
        if (order != null)
        {
            db.Orders.Remove(order);
            db.SaveChanges();
        }

        LoadOrders();
    }
}