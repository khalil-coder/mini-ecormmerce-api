using System.ComponentModel.DataAnnotations.Schema;
#pragma warning disable CS8618
namespace mini_ecormmerce_api.Models
{
    [NotMapped]
    public class Order
    {
        public int Id { get; set; }
        public int OrderItemId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Processing";
        public virtual OrderItem? OrderItem { get; set; }

    }
}
