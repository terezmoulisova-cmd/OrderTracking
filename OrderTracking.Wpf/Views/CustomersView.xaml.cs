using System.ComponentModel;
using System.Windows.Controls;
using OrderTracking.Wpf.ViewModels;

namespace OrderTracking.Wpf.Views;

public partial class CustomersView : UserControl
{
    public CustomersView()
    {
        InitializeComponent();
        if (!DesignerProperties.GetIsInDesignMode(this))
            DataContext = new CustomersViewModel();
    }
}
