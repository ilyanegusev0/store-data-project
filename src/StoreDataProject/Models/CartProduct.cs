using StoreDataProject.Interfaces;

namespace StoreDataProject.Models
{
    public class CartProduct : IEntity
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public CartProduct(int cartId, int productId, int quantity = 1)
        {
            CartId = cartId;
            ProductId = productId;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"ID: {Id} | CartId: {CartId} | ProductId: {ProductId} | Quantity: {Quantity}";
        }
    }
}
