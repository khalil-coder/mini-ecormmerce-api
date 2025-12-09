using Microsoft.AspNetCore.Mvc;
using mini_ecormmerce_api.DTOs.OrderItems;
using mini_ecormmerce_api.DTOs.Products;
using mini_ecormmerce_api.Services.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace mini_ecormmerce_api.Controllers
{
    /// <summary>
    /// Manage order-related operations
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController(IOrderItemService orderItemService) : ControllerBase
    {

        private readonly IOrderItemService _orderItemService = orderItemService;

        /// <summary>
        /// Place an order
        /// </summary>
        /// <param name="placeOrders">Request body for series of order</param>
        [HttpPost]
        [SwaggerOperation(Summary = "Place an order", Description = "Place an order on products.")]
        [ProducesResponseType<ICollection<OrderItemDTO>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> PlaceOrdersAsync([FromBody] PlaceOrders placeOrders)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var order = await _orderItemService.ProcessOrdersAsync(placeOrders);
            return Ok(order.Value);
        }

        /// <summary>
        /// Retrieves all ordered items
        /// </summary>
        [HttpGet]
        [SwaggerOperation(Summary = "Get all ordered items", Description = "Retrieves all ordered items")]
        [ProducesResponseType<ICollection<OrderItemDTO>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrderedItemsAsync()
        {
            var orderedItems = await _orderItemService.GetAllOrderedItemsAsync();
            if (!orderedItems.Success)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, orderedItems.Error);
            }
            return Ok(orderedItems.Value);
        }

        /// <summary>
        /// Retrieves all ordered items by product ID
        /// </summary>
        /// <param name="productId">Product unique ID</param>
        [HttpGet("{productId}")]
        [SwaggerOperation(Summary = "Get all ordered items by product ID", Description = "Retrieves all ordered items by product ID")]
        [ProducesResponseType<ICollection<OrderItemDTO>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrderedItemsByProductIdAsync(int productId)
        {
            var orderedItems = await _orderItemService.GetOrderedItemsByProductIdAsync(productId);
            if (!orderedItems.Success)
            {
                if (orderedItems.Error!.Code == "NotFound")
                    return NotFound(orderedItems.Error.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, orderedItems.Error);
            }
            return Ok(orderedItems.Value);
        }

        /// <summary>
        /// Retrieves all ordered items by product name
        /// </summary>
        /// <param name="productName"></param>
        /// <returns></returns>
        [HttpGet("Products/{productName}")]
        [SwaggerOperation(Summary = "Get all ordered items by product name", Description = "Retrieves all ordered items by product unique name")]
        [ProducesResponseType<ICollection<OrderItemDTO>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrderedItemsByProductNameAsync(string productName)
        {
            var orderedItems = await _orderItemService.GetOrderedItemsByProductNameAsync(productName);
            if (!orderedItems.Success)
            {
                if (orderedItems.Error!.Code == "NotFound")
                    return NotFound(orderedItems.Error.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, orderedItems.Error);
            }
            return Ok(orderedItems.Value);
        }

    }
}
