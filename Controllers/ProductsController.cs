using Microsoft.AspNetCore.Mvc;
using mini_ecormmerce_api.DTOs.Products;
using mini_ecormmerce_api.Models;
using mini_ecormmerce_api.Services.Interfaces;
using mini_ecormmerce_api.Utils;
using Swashbuckle.AspNetCore.Annotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace mini_ecormmerce_api.Controllers
{
    /// <summary>
    /// Manages product-related operations
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        private readonly IProductService _productService = productService;


        /// <summary>
        /// Retrieves a list of all product items.
        /// </summary>
        [HttpGet]
        [SwaggerOperation(Summary = "Get all products", Description = "Retrieves a list of all product items.")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ICollection<ProductDTO>))]
        public async Task<IActionResult> GetProductsAsync()
        {
            Result<ICollection<ProductDTO>> products = await _productService.GetAllProductsAsync();
            if (!products.Success)
                return StatusCode(500, products.Error);
            return Ok(products.Value);
        }


        /// <summary>
        /// Get a product by id.
        /// </summary>
        /// <param name="id">Product unique ID</param>
        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Get a product item by ID", Description = "Retrieve a specific product item by its unique ID")]
        [ProducesResponseType<ProductDTO>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductByIdAsync([SwaggerParameter(Description = "Product unique ID", Required = true)] int id)
        {
            Result<ProductDTO> product = await _productService.GetProductByIdAsync(id);
            if (!product.Success)
            {
                if (product.Error!.Code == "NotFound")
                {
                    return NotFound(product.Error.Message);
                }
                return StatusCode(500, product.Error.Message);
            }
            return Ok(product.Value);
        }

        /// <summary>
        /// Get a product stock quantity.
        /// </summary>
        /// <param name="id">Product unique ID</param>
        [HttpGet("StockQuantity/{id}")]
        [SwaggerOperation(Summary = "Get stock quantity for product item by ID", Description = "Retrieve the stock quantity for specific product item by its unique ID")]
        [ProducesResponseType<int>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStockQuantityAsync([SwaggerParameter(Description = "Product unique ID", Required = true)] int id)
        {
            var product = await _productService.GetProductStockQuantityAsync(id);
            if (!product.Success)
            {
                if (product.Error!.Code == "NotFound")
                {
                    return NotFound(product.Error.Message);
                }
                return StatusCode(500, product.Error.Message);
            }
            return Ok(product.Value);
        }


        /// <summary>
        /// Get a product by name.
        /// </summary>
        /// <param name="name">Product unique name</param>
        [HttpGet("ProductByName/{name}")]
        [SwaggerOperation(Summary = "Get a product item by name", Description = "Retrieve a specific product item by its unique product name")]
        [ProducesResponseType<ProductDTO>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductByNameAsync([SwaggerParameter(Description = "Product unique name", Required = true)] string name)
        {
            Result<ProductDTO> product = await _productService.GetProductByNameAsync(name);
            if (!product.Success)
            {
                if (product.Error!.Code == "NotFound")
                {
                    return NotFound(product.Error.Message);
                }
                return StatusCode(500, product.Error.Message);
            }
            return Ok(product.Value);
        }

        /// <summary>
        /// Add a new product
        /// </summary>
        /// <param name="product">Create product DTO</param>
        [HttpPost]
        [SwaggerOperation(Summary = "Add a product", Description = "Create a new product.")]
        [ProducesResponseType<CreateProductDTO>(StatusCodes.Status201Created)]
        public async Task<IActionResult> AddProductAsync([FromBody] CreateProductDTO product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newProduct = await _productService.AddProductAsync(product);
            if (!newProduct.Success)
            {
                if (newProduct.Error!.Code == "DuplicateNameError")
                {
                    return BadRequest(newProduct.Error.Message);
                }
                if (newProduct.Error!.Code == "BadProduct")
                {
                    return BadRequest(newProduct.Error.Message);
                }
                return StatusCode(500, newProduct.Error);
            }
            return Created(nameof(AddProductAsync), newProduct.Value);

        }


        /// <summary>
        /// Update a product.
        /// </summary>
        /// <param name="id">Product unique ID</param>
        /// <param name="product">Update product DTO</param>
        [HttpPatch("{id}")]
        [SwaggerOperation(Summary = "Update a product item", Description = "Update a specific product item by its unique ID")]
        [ProducesResponseType<ProductDTO>(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProductAsync(int id, [FromBody] UpdateProductDTO product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var updatedProduct = await _productService.UpdateProductAsync(id, product);
            if (!updatedProduct.Success)
            {
                var error = updatedProduct.Error;
                if (error!.Code == "NotFound")
                {
                    return NotFound(error.Message);
                }
                if (error!.Code == "BadProduct")
                {
                    return BadRequest(error.Message);
                }
                if (error!.Code == "ConcurrencyConflictError")
                    return Conflict(error.Message);
                return StatusCode(500, error);
            }
            return Ok(updatedProduct.Value);

        }


        /// <summary>
        /// Delete a product.
        /// </summary>
        /// <param name="id">Product unique ID</param>
        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Delete a product", Description = "Delete a specific product item by its unique ID")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteProductAsync(int id)
        {
            var deletedProduct = await _productService.DeleteProductAsync(id);
            if (!deletedProduct.Success)
            {
                if (!deletedProduct.Success)
                {
                    var error = deletedProduct.Error;
                    if (error!.Code == "NotFound")
                    {
                        return NotFound(error.Message);
                    }

                    if (error!.Code == "ConcurrencyConflictError")
                        return Conflict(error.Message);
                    return StatusCode(500, error);
                }
            }
            return NoContent();
        }

        /// <summary>
        /// Restock a product
        /// </summary>
        /// <param name="id">Product unique ID</param>
        /// <param name="stockQuantity">Stock quantity body</param>

        [HttpPost("Restock/{id}")]
        [SwaggerOperation(Summary = "Restock a product item", Description = "Restock a specific product item by its unique ID")]
        [ProducesResponseType<string>(StatusCodes.Status200OK)]
        public async Task<IActionResult> RestockProductAsync(int id, [FromBody] UpdateStockQuantity stockQuantity)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var restock = await _productService.RestockProductAsync(id, stockQuantity);
            if (!restock.Success)
            {
                var error = restock.Error;
                if (error!.Code == "NotFound")
                {
                    return NotFound(error.Message);
                }
                if (error!.Code == "BadStockQuantity")
                {
                    return BadRequest(error.Message);
                }

                if (error!.Code == "ConcurrencyConflictError")
                    return Conflict(error.Message);
                return StatusCode(500, restock.Error);
            }
            return Ok("Product was restocked!");
        }
    }
}
