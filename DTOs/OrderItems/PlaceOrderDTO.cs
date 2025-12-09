namespace mini_ecormmerce_api.DTOs.OrderItems
{
    public class ItemDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }

    }
    public class PlaceOrders
    {
        public ICollection<ItemDTO> OrdersDTO { get; set; } = [];
    }
}
