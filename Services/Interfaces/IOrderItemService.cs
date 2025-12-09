using mini_ecormmerce_api.DTOs.OrderItems;
using mini_ecormmerce_api.Utils;

namespace mini_ecormmerce_api.Services.Interfaces
{
    public interface IOrderItemService
    {
        Task<Result<OrderItemDTO>> PlaceOrderAsync(ItemDTO orderItem);
        Task<Result<ICollection<OrderItemDTO>>> ProcessOrdersAsync(PlaceOrders orders);
        Task<Result<ICollection<OrderItemDTO>>> GetOrderedItemsByProductNameAsync(string productName);
        Task<Result<ICollection<OrderItemDTO>>> GetOrderedItemsByProductIdAsync(int productId);
        Task<Result<ICollection<OrderItemDTO>>> GetAllOrderedItemsAsync();
    }
}
