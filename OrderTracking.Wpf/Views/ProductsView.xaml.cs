using System.ComponentModel;
using System.Windows.Controls;
using OrderTracking.Wpf.ViewModels;

namespace OrderTracking.Wpf.Views;

public partial class ProductsView : UserControl
{
    public ProductsView()
    {
        InitializeComponent();
        if (!DesignerProperties.GetIsInDesignMode(this))
            DataContext = new ProductsViewModel();
    }
}