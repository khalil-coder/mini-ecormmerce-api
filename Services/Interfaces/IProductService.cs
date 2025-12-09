using mini_ecormmerce_api.DTOs.Products;
using mini_ecormmerce_api.Models;
using mini_ecormmerce_api.Utils;

namespace mini_ecormmerce_api.Services.Interfaces
{
    public interface IProductService
    {
        Task<Result<CreateProductDTO>> AddProductAsync(CreateProductDTO product);
        Task<Result<ProductDTO>> UpdateProductAsync(int productId, UpdateProductDTO product);
        Task<Result<bool>> DeleteProductAsync(int productId);
        Task<Result<ProductDTO>> GetProductByIdAsync(int productId);
        Task<Result<ProductDTO>> GetProductByNameAsync(string productName);
        Task<Result<ICollection<ProductDTO>>> GetAllProductsAsync();
        Task<Result<bool>> RestockProductAsync(int productId, UpdateStockQuantity stockQuantity);
        Task<Result<int>> GetProductStockQuantityAsync(int productId);

    }
}
