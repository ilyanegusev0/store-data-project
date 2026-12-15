using StoreDataProject.Models;

namespace StoreDataProject.Data
{
    public class DB
    {
        public DBTable<Product> Products { get; }
        public DBTable<Category> Categories { get; }
        public DBTable<ProductCategory> ProductCategories { get; }

        public DBTable<Customer> Customers { get; }
        public DBTable<Cart> Carts { get; }
        public DBTable<CartProduct> CartProducts { get; }

        public DBTable<Employee> Employees { get; }

        public DBTable<Order> Orders { get; }
        public DBTable<OrderProduct> OrderProducts { get; }

        public DB()
        {
            Products = new DBTable<Product>("Products");

            Categories = new DBTable<Category>("Categories");
            ProductCategories = new DBTable<ProductCategory>("ProductCategories");

            Customers = new DBTable<Customer>("Customers");
            Carts = new DBTable<Cart>("Carts");
            CartProducts = new DBTable<CartProduct>("CartProducts");

            Employees = new DBTable<Employee>("Employees");

            Orders = new DBTable<Order>("Orders");
            OrderProducts = new DBTable<OrderProduct>("OrderProducts");
        }
    }
}
