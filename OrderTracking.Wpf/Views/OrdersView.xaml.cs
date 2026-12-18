using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using OrderTracking.Wpf.ViewModels;

namespace OrderTracking.Wpf.Views;

public partial class OrdersView : UserControl
{
    public OrdersView()
    {
        InitializeComponent();
        if (DesignerProperties.GetIsInDesignMode(this)) return;

        DataContext = new OrdersViewModel();
        IsVisibleChanged += OnIsVisibleChanged;
    }

    // Při přepnutí na záložku Objednávky se znovu načtou seznamy
    // odběratelů, dodavatelů a zboží (mohly se mezitím změnit).
    private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if ((bool)e.NewValue && DataContext is OrdersViewModel vm)
            vm.Refresh();
    }
}