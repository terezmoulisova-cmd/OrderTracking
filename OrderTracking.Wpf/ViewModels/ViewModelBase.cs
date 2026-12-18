using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderTracking.Wpf.ViewModels
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // Přidejte tento konstruktor pro potlačení varování CS0067
        public ViewModelBase()
        {
            // Událost PropertyChanged je používána v OnPropertyChanged,
            // takže varování CS0067 lze ignorovat, nebo potlačit pomocí atributu.
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
