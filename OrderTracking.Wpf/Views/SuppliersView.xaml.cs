using System.ComponentModel;
using System.Windows.Controls;
using OrderTracking.Wpf.ViewModels;

namespace OrderTracking.Wpf.Views;

public partial class SuppliersView : UserControl
{
    public SuppliersView()
    {
        InitializeComponent();
        if (!DesignerProperties.GetIsInDesignMode(this))
            DataContext = new SuppliersViewModel();
    }
}