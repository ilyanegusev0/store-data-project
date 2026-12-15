using StoreDataProject.Data;
using StoreDataProject.Models;
using StoreDataProject.Services;

namespace StoreDataProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Setting up

            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Initialization

            var db = new DB();

            // Services

            var storeService = new StoreService(db);
            var reportService = new ReportService(db);
            var cartService = new CartService(db, storeService);
            var orderService = new OrderService(db, storeService, cartService);

            // Categories

            storeService.AddCategory("Мобільні телефони");
            storeService.AddCategory("Ноутбуки");
            storeService.AddCategory("Акційні пропозиції");

            // Products

            storeService.AddProduct("Apple iPhone 17", 43169, "Ноутбуки серії Lenovo LOQ 15AHP10 середнього цінового сегменту з високою продуктивністю.", [2, 3]);
            storeService.AddProduct("Lenovo LOQ 15AHP10", 51099, "Глобальна версія примітного китайського смартфона Xiaomi Redmi Turbo 5 Max, що представляє сильний середній клас мобільних пристроїв.", [1]);
            storeService.AddProduct("Poco X8 Pro Max", 21815, "Базова версія iPhone 17-го покоління, представлена у 2025 році.", [1, 3]);

            // Customers

            storeService.AddCustomer("Alex");
            storeService.AddCustomer("Jhon");
            storeService.AddCustomer("Arthur");

            storeService.DepositToCustomerBalance(1, 1000000);
            storeService.DepositToCustomerBalance(2, 2000000);

            // Employees

            storeService.AddEmployee("Bill", "CEO");
            storeService.AddEmployee("Bob", "Manager", 1);
            storeService.AddEmployee("Jane", "Worker", 2);
            storeService.AddEmployee("Kenny", "Worker", 2);

            // Orders

            cartService.AddProductToCart(1, 1);
            cartService.AddProductToCart(1, 2, 2);
            orderService.CreateOrder(1, 3);

            cartService.AddProductToCart(2, 1);
            cartService.AddProductToCart(2, 1);
            cartService.AddProductToCart(2, 1);
            orderService.CreateOrder(2, 4);

            // Demonstration

            reportService.DisplayReport();
        }
    }
}
