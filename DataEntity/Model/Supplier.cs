using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PropertyChanged;

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface]
    [Table("Suppliers")]
    public class Supplier : BaseModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Název dodavatele je povinný.")]
        [StringLength(100, ErrorMessage = "Název je omezen na 100 znaků.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Adresa dodavatele je povinná.")]
        [StringLength(200, ErrorMessage = "Adresa je omezena na 200 znaků.")]
        public string Address { get; set; } = "";

        public virtual ObservableCollection<Order> Orders { get; set; } = new();
    }
}