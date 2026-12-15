using StoreDataProject.Interfaces;

namespace StoreDataProject.Models
{
    public class OrderProduct : IEntity
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public OrderProduct(int orderId, int productId, int quantity, decimal price)
        {
            OrderId = orderId;
            ProductId = productId;
            Quantity = quantity;
            Price = price;
        }

        public override string ToString()
        {
            return $"ID: {Id} | OrderId: {OrderId} | ProductId: {ProductId} | Quantity: {Quantity} | Price: ₴{Price:F2}";
        }
    }
}
