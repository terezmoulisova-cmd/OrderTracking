using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PropertyChanged;

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface]
    [Table("Products")]
    public class Product : BaseModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Název zboží je povinný.")]
        [StringLength(100, ErrorMessage = "Název je omezen na 100 znaků.")]
        public string Name { get; set; } = "";

        [EnumDataType(typeof(DataEntity.Unit), ErrorMessage = "Neplatná měrná jednotka.")]
        public Unit Unit { get; set; }

        public virtual ObservableCollection<OrderItem> Items { get; set; } = new();
    }
}