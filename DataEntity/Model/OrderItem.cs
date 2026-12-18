using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using PropertyChanged;

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface]
    [Table("OrderItems")]
    [PrimaryKey(nameof(OrderId), nameof(ProductId))]
    [Index(nameof(OrderId), nameof(ItemNumber), IsUnique = true)]
    public class OrderItem : BaseModel
    {
        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        [DeleteBehavior(DeleteBehavior.Cascade)]
        public virtual Order Order { get; set; } = null!;

        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Product Product { get; set; } = null!;

        public int ItemNumber { get; set; }

        [Precision(18, 3)]
        [Range(0.001, 1000000, ErrorMessage = "Počet musí být kladný (nejvýše 1 000 000).")]
        public decimal Quantity { get; set; }
    }
}