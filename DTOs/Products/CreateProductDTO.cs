using System.ComponentModel.DataAnnotations;
#pragma warning disable CS8618
namespace mini_ecormmerce_api.DTOs.Products
{
    public class CreateProductDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; }

        [Range(0.01, int.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }
    }
}
