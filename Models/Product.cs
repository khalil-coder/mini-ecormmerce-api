using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
#pragma warning disable CS8618
namespace mini_ecormmerce_api.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }

        [Required]
        public int StockQuatity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // Concurrency token
        [Timestamp]
        public byte[] RowVersion { get; set; }

        public virtual ICollection<OrderItem>? Items { get; set; }
    }

    [NotMapped]
    public class UpdateStockQuantity
    {
        public int StockQuantity { get; set; }
    }
}
