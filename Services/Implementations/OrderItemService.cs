using Microsoft.EntityFrameworkCore;
using mini_ecormmerce_api.Data;
using mini_ecormmerce_api.DTOs.OrderItems;
using mini_ecormmerce_api.Models;
using mini_ecormmerce_api.Services.Interfaces;
using mini_ecormmerce_api.Utils;

namespace mini_ecormmerce_api.Services.Implementations
{
    public class OrderItemService(ShopDbContext context, ILogger<OrderItemService> logger) : IOrderItemService
    {
        private readonly ShopDbContext _context = context;
        private readonly ILogger<OrderItemService> _logger = logger;

        public async Task<Result<ICollection<OrderItemDTO>>> GetAllOrderedItemsAsync()
        {
            try
            {
                var orderedItems = _context.OrderItems.Select(o => new OrderItemDTO() { Id = o.Id, OrderTrackId = o.OrderTrackId, LineTotal = o.LineTotal, ProductId = o.ProductId, Quantity = o.Quantity, UnitPrice = o.UnitPrice });
                return Result<ICollection<OrderItemDTO>>.Ok(await orderedItems.ToListAsync());
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message, "Failed to get ordered items.");
                return Result<ICollection<OrderItemDTO>>.Fail(new Error("Unable retrieve ordered item! Please try again later.", "UnexpectedError"));
            }
        }

        public async Task<Result<ICollection<OrderItemDTO>>> GetOrderedItemsByProductIdAsync(int productId)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    return Result<ICollection<OrderItemDTO>>.Fail(new Error("Product not found.", "NotFound"));
                }
                var orderedItems = product.Items?.Select(o => new OrderItemDTO() { Id = o.Id, OrderTrackId = o.OrderTrackId, LineTotal = o.LineTotal, ProductId = o.ProductId, Quantity = o.Quantity, UnitPrice = o.UnitPrice });
                return Result<ICollection<OrderItemDTO>>.Ok(orderedItems?.ToList() ?? []);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message, "Failed to get ordered items.");
                return Result<ICollection<OrderItemDTO>>.Fail(new Error("Unable retrieve ordered item! Please try again later.", "UnexpectedError"));
            }
        }

        public async Task<Result<ICollection<OrderItemDTO>>> GetOrderedItemsByProductNameAsync(string productName)
        {
            try
            {
                var product = await (from _product in _context.Products
                                     where _product.Name.ToLower()
                                     .Equals(productName.ToLower())
                                     select _product).FirstOrDefaultAsync();
                if (product == null)
                {
                    return Result<ICollection<OrderItemDTO>>.Fail(new Error("Product not found.", "NotFound"));
                }
                var orderedItems = product.Items?.Select(o => new OrderItemDTO() { Id = o.Id, OrderTrackId = o.OrderTrackId, LineTotal = o.LineTotal, ProductId = o.ProductId, Quantity = o.Quantity, UnitPrice = o.UnitPrice });
                return Result<ICollection<OrderItemDTO>>.Ok(orderedItems?.ToList() ?? []);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message, "Failed to get ordered items.");
                return Result<ICollection<OrderItemDTO>>.Fail(new Error("Unable retrieve ordered item! Please try again later.", "UnexpectedError"));
            }
        }

        public async Task<Result<OrderItemDTO>> PlaceOrderAsync(ItemDTO item)
        {
            int productQuantity = item.Quantity;
            try
            {

                if (productQuantity <= 0)
                {
                    return Result<OrderItemDTO>.Fail(new Error("Product quantity must be greater than 0.", "InvalidProductQuantity"));
                }

                Product? product = await _context.Products.FindAsync(item.ProductId);
                if (product == null)
                {
                    return Result<OrderItemDTO>.Fail(new Error("Product not found.", "NotFound"));
                }

                // Validate quantity against product StockQuantity
                if (product.StockQuatity == 0)
                {
                    return Result<OrderItemDTO>.Fail(new Error("Product is out of stock.", "NotEnoughStock"));

                }
                if (product.StockQuatity < productQuantity)
                {
                    return Result<OrderItemDTO>.Fail(new Error("Quantity requested exceeded the product stock quantity.", "NotEnoughStock"));
                }

                product.StockQuatity -= productQuantity;

                OrderItem orderItem = new() { Quantity = productQuantity, ProductId = item.ProductId, LineTotal = product.Price * productQuantity, UnitPrice = product.Price, Product = product };
                var order = (await _context.OrderItems.AddAsync(orderItem)).Entity;

                _context.Products.Update(product);
                await _context.SaveChangesAsync();

                OrderItemDTO orderItemDTO = new() { Id = order.Id, Quantity = productQuantity, ProductId = orderItem.ProductId, LineTotal = product.Price * productQuantity, UnitPrice = product.Price, OrderTrackId = orderItem.OrderTrackId };
                return Result<OrderItemDTO>.Ok(orderItemDTO);

            }
            catch (DbUpdateConcurrencyException)
            {

                return Result<OrderItemDTO>.Fail(new Error("Concurrency conflict. Please try again later.", "ConcurrencyConflictError"));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message, "Order failed.");
                return Result<OrderItemDTO>.Fail(new Error("Unable to place an order! Please try again later.", "UnexpectedError"));
            }

        }

        public async Task<Result<ICollection<OrderItemDTO>>> ProcessOrdersAsync(PlaceOrders orders)
        {
            ICollection<OrderItemDTO> results = [];
            var OrderProcessing = PlaceOrderAsync;
            foreach (ItemDTO order in orders.OrdersDTO)
            {
                var res = await OrderProcessing(order);
                if (res.Success)
                    results.Add(res.Value!);
            }
            return Result<ICollection<OrderItemDTO>>.Ok(results);
        }
    }
}
