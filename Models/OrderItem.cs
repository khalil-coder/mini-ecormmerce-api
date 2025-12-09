
using System.ComponentModel.DataAnnotations.Schema;
#pragma warning disable CS8618
namespace mini_ecormmerce_api.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal LineTotal { get; set; }
        public string OrderTrackId { get; set; } = Guid.NewGuid().ToString()[..8];

        // Navigation properties
        public virtual Product? Product { get; set; }
        public virtual ICollection<Order>? Orders { get; set; } = [];
    }
}
