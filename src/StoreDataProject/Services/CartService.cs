using StoreDataProject.Data;
using StoreDataProject.Models;
using StoreDataProject.Utils;

namespace StoreDataProject.Services
{
    public class CartService
    {
        public DB DB { get; set; }
        public StoreService StoreService { get; set; }

        public CartService(DB db, StoreService storeService)
        {
            DB = db;
            StoreService = storeService;
        }

        public Cart GetCartOrThrow(int customerId)
        {
            StoreService.GetCustomerOrThrow(customerId);

            var cart = DB.Carts.Items.FirstOrDefault(c => c.CustomerId == customerId);

            if (cart is null)
                throw new ArgumentException($"Cart for customer #{customerId} does not exist", nameof(customerId));

            return cart;
        }

        public CartProduct GetCartProductOrThrow(int cartId, int productId)
        {
            StoreService.GetProductOrThrow(productId);

            var cartProduct = DB.CartProducts.Items.FirstOrDefault(cp => cp.CartId == cartId && cp.ProductId == productId);

            if (cartProduct is null)
                throw new ArgumentException($"Product #{productId} is not in cart #{cartId}", nameof(productId));

            return cartProduct;
        }

        public Cart GetOrCreateCart(int customerId)
        {
            StoreService.GetCustomerOrThrow(customerId);

            var cart = DB.Carts.Items.FirstOrDefault(c => c.CustomerId == customerId);

            if (cart is null)
            {
                cart = new Cart(customerId);
                DB.Carts.AddItem(cart);
            }

            return cart;
        }

        public List<CartProduct> GetCartProducts(int customerId)
        {
            var cart = GetCartOrThrow(customerId);

            return DB.CartProducts.Items
                .Where(cp => cp.CartId == cart.Id)
                .ToList();
        }

        public void AddProductToCart(int customerId, int productId, int quantity = 1)
        {
            ValidationHelper.EnsurePositive(quantity, "Quantity must be positive", nameof(quantity));

            StoreService.GetProductOrThrow(productId);

            var cart = GetOrCreateCart(customerId);

            var cartProduct = DB.CartProducts.Items.FirstOrDefault(cp => cp.CartId == cart.Id && cp.ProductId == productId);

            if (cartProduct is not null)
            {
                cartProduct.Quantity += quantity;
                return;
            }

            cartProduct = new CartProduct(cart.Id, productId, quantity);
            DB.CartProducts.AddItem(cartProduct);
        }

        public void RemoveProductFromCart(int customerId, int productId)
        {
            var cart = GetCartOrThrow(customerId);
            var cartProduct = GetCartProductOrThrow(cart.Id, productId);

            DB.CartProducts.RemoveById(cartProduct.Id);
        }

        public void ClearCart(int customerId)
        {
            StoreService.GetCustomerOrThrow(customerId);

            var cart = DB.Carts.Items.FirstOrDefault(c => c.CustomerId == customerId);

            if (cart is null)
                return;

            foreach (var cp in GetCartProducts(customerId))
                DB.CartProducts.RemoveById(cp.Id);
        }

        public void UpdateCartProductQuantity(int customerId, int productId, int quantity = 1)
        {
            ValidationHelper.EnsurePositive(quantity, "Quantity must be positive", nameof(quantity));

            var cart = GetCartOrThrow(customerId);
            var cartProduct = GetCartProductOrThrow(cart.Id, productId);

            cartProduct.Quantity = quantity;
        }
    }
}
