using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using PropertyChanged;

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface]
    [Table("Orders")]
    public class Order : BaseModel
    {
        [Key]
        public int Id { get; set; }

        public int SupplierId { get; set; }

        [ForeignKey(nameof(SupplierId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Supplier Supplier { get; set; } = null!;

        public int CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Customer Customer { get; set; } = null!;

        public DateTime SentDate { get; set; } = DateTime.Today;

        public DateTime RequestedDeliveryDate { get; set; }

        public virtual ObservableCollection<OrderItem> Items { get; set; } = new();
    }
}