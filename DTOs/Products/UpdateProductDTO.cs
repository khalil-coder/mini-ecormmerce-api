using System.ComponentModel.DataAnnotations;
namespace mini_ecormmerce_api.DTOs.Products
{
    public class UpdateProductDTO
    {
        [MaxLength(100)]
        public string? Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0.01, int.MaxValue)]
        public decimal? Price { get; set; }
    }
}
