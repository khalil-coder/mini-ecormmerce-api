using Microsoft.EntityFrameworkCore;
using mini_ecormmerce_api.Data;
using mini_ecormmerce_api.DTOs.Products;
using mini_ecormmerce_api.Models;
using mini_ecormmerce_api.Services.Interfaces;
using mini_ecormmerce_api.Utils;

namespace mini_ecormmerce_api.Services.Implementations
{
    public class ProductService(ShopDbContext context, ILogger<ProductService> logger) : IProductService
    {
        private readonly ShopDbContext _context = context;
        private readonly ILogger<ProductService> logger = logger;

        public async Task<Result<CreateProductDTO>> AddProductAsync(CreateProductDTO productDTO)
        {
            if (productDTO == null)
            {
                return Result<CreateProductDTO>.Fail(new Error("Product can not be null", "BadProduct"));
            }
            Product product = new() { Description = productDTO.Description.Trim(), Name = productDTO.Name.Trim(), Price = productDTO.Price, StockQuatity = productDTO.StockQuantity };

            try
            {

                Product _product = (await _context.Products.AddAsync(product)).Entity;
                int saved = await _context.SaveChangesAsync();
                return Result<CreateProductDTO>.Ok(productDTO);
            }
            catch (DbUpdateException)
            {
                return Result<CreateProductDTO>.Fail(new Error("A product with this name already exists", "DuplicateNameError"));

            }
            catch (Exception e)
            {
                logger.LogError(e.Message, "Failed to add a new product.");
                return Result<CreateProductDTO>.Fail(new Error("Unexpected error occurred!", "UnexpectedError"));
            }

        }

        public async Task<Result<bool>> DeleteProductAsync(int productId)
        {
            try
            {

                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    return Result<bool>.Fail(new Error("Product not found.", "NotFound"));
                }
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return Result<bool>.Ok(true);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result<bool>.Fail(new Error("Concurrency conflict. Please try again later.", "ConcurrencyConflictError"));
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, "Unable to delete a product.");
                return Result<bool>.Fail(new Error("Unexpected error occured!", "UnexpectedError"));
            }

        }

        public async Task<Result<ICollection<ProductDTO>>> GetAllProductsAsync()
        {
            try
            {
                var productsDTO = _context.Products.Select(p => new ProductDTO() { Description = p.Description, Name = p.Name, Id = p.Id, Price = p.Price });
                return Result<ICollection<ProductDTO>>.Ok(await productsDTO.ToListAsync());
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, "Unable to delete a product.");
                return Result<ICollection<ProductDTO>>.Fail(new Error("Unexpected error occured!", "UnexpectedError"));
            }
        }

        public async Task<Result<ProductDTO>> GetProductByIdAsync(int productId)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    return Result<ProductDTO>.Fail(new Error("Product not found", "NotFound"));
                }
                ProductDTO productDTO = new() { Description = product.Description, Name = product.Name, Price = product.Price, Id = product.Id };
                return Result<ProductDTO>.Ok(productDTO);
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, "Failed to retrieve products.");
                return Result<ProductDTO>.Fail(new Error("Unable to retrieve the products", "UnexpectedError"));
            }


        }

        public async Task<Result<ProductDTO>> GetProductByNameAsync(string productName)
        {
            try
            {
                var product = await _context.Products
                    .Where(p => p.Name.ToLower().Equals(productName.ToLower()))
                    .FirstOrDefaultAsync();
                if (product == null)
                {
                    return Result<ProductDTO>.Fail(new Error("Product not found.", "NotFound"));
                }
                ProductDTO productDTO = new() { Description = product.Description, Name = product.Name, Price = product.Price, Id = product.Id };
                return Result<ProductDTO>.Ok(productDTO);
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, "Unable to retrieve a product.");
                return Result<ProductDTO>.Fail(new Error("Unable to retrieve the product", "UnexpectedError"));
            }
        }

        public async Task<Result<ProductDTO>> UpdateProductAsync(int productId, UpdateProductDTO updateProductDTO)
        {
            if (updateProductDTO == null)
            {
                return Result<ProductDTO>.Fail(new Error("Product can not be null", "BadProduct"));
            }
            try
            {
                var oldProduct = await _context.Products.FindAsync(productId);
                if (oldProduct == null)
                {
                    return Result<ProductDTO>.Fail(new Error("Product not found", "NotFound"));
                }

                // Update old product
                if (!string.IsNullOrWhiteSpace(updateProductDTO.Name))
                    oldProduct.Name = updateProductDTO.Name.Trim();
                if (updateProductDTO.Price != null)
                    oldProduct.Price = (decimal)updateProductDTO.Price;
                if (!string.IsNullOrWhiteSpace(updateProductDTO.Description))
                    oldProduct.Description = updateProductDTO.Description.Trim();

                _context.Products.Update(oldProduct);
                await _context.SaveChangesAsync();

                ProductDTO productDTO = new() { Description = oldProduct.Description, Name = oldProduct.Name, Price = oldProduct.Price, Id = productId };
                return Result<ProductDTO>.Ok(productDTO);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result<ProductDTO>.Fail(new Error("Concurrency conflict. Please try again later.", "ConcurrencyConflictError"));
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, "Unable to update a product.");
                return Result<ProductDTO>.Fail(new Error("Unexpected error occured!", "UnexpectedError"));
            }
        }


        public async Task<Result<bool>> RestockProductAsync(int productId, UpdateStockQuantity stock)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    return Result<bool>.Fail(new Error("Product not found", "NotFound"));
                }
                if (stock.StockQuantity <= 0)
                {
                    return Result<bool>.Fail(new Error("StockQuantity must be greater than 0.", "BadStockQuantity"));
                }
                product.StockQuatity += stock.StockQuantity;
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
                return Result<bool>.Ok(true);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result<bool>.Fail(new Error("Concurrency conflict. Please try again later.", "ConcurrencyConflictError"));
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, "Unable to update a product.");
                return Result<bool>.Fail(new Error("Unexpected error occured!", "UnexpectedError"));
            }
        }

        public async Task<Result<int>> GetProductStockQuantityAsync(int productId)
        {
            try
            {

                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    return Result<int>.Fail(new Error("Product not found", "NotFound"));
                }
                return Result<int>.Ok(product.StockQuatity);
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, "Unable to retrieve stock quantity for this product.");
                return Result<int>.Fail(new Error("Unexpected error occured!", "UnexpectedError"));
            }
        }
    }
}
