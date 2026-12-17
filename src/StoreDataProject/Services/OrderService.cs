using StoreDataProject.Data;
using StoreDataProject.Models;

namespace StoreDataProject.Services
{
    public class OrderService
    {
        public DB DB { get; set; }
        public StoreService StoreService { get; set; }
        public CartService CartService { get; set; }

        public OrderService(DB db, StoreService storeService, CartService cartService)
        {
            DB = db;
            StoreService = storeService;
            CartService = cartService;
        }

        public List<Order> GetAllOrders()
        {
            return DB.Orders.Items.ToList();
        }

        public List<OrderProduct> GetOrderProductsOrThrow(int orderId)
        {
            GetOrderOrThrow(orderId);

            return DB.OrderProducts.Items
                .Where(op => op.OrderId == orderId)
                .ToList();
        }

        public List<Order> GetEmployeeOrdersOrThrow(int employeeId)
        {
            StoreService.GetEmployeeOrThrow(employeeId);

            return DB.Orders.Items
                .Where(o => o.EmployeeId == employeeId)
                .ToList();
        }

        public Order GetOrderOrThrow(int orderId)
        {
            var order = DB.Orders.GetById(orderId);

            if (order is null)
                throw new ArgumentException($"Order #{orderId} does not exist", nameof(orderId));

            return order;
        }

        public List<Order> GetCustomerOrdersOrThrow(int customerId)
        {
            StoreService.GetCustomerOrThrow(customerId);

            return DB.Orders.Items
                .Where(o => o.CustomerId == customerId)
                .ToList();
        }

        public Order CreateOrder(int customerId, int employeeId)
        {
            StoreService.GetEmployeeOrThrow(employeeId);

            var cart = CartService.GetCartOrThrow(customerId);
            var cartProducts = CartService.GetCartProducts(customerId);

            if (cartProducts.Count <= 0)
                throw new ArgumentException($"Cart #{cart.Id} is empty", nameof(customerId));

            var orderItems = new Dictionary<Product, int>();

            decimal totalAmount = 0;
            foreach (var cp in cartProducts)
            {
                var product = StoreService.GetProductOrThrow(cp.ProductId);
                orderItems.Add(product, cp.Quantity);
                totalAmount += product.Price * cp.Quantity;
            }

            StoreService.WithdrawFromCustomerBalance(customerId, totalAmount);

            var order = new Order(customerId, employeeId);
            DB.Orders.AddItem(order);

            foreach (var (product, quantity) in orderItems)
            {
                var orderProduct = new OrderProduct(order.Id, product.Id, quantity, product.Price);
                DB.OrderProducts.AddItem(orderProduct);
            }

            CartService.ClearCart(customerId);

            return order;
        }
    }
}
