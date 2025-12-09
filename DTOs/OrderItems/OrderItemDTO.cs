using mini_ecormmerce_api.Models;

namespace mini_ecormmerce_api.DTOs.OrderItems
{
    public class OrderItemDTO
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
        public required string OrderTrackId { get; set; }


    }
}
