using StoreDataProject.Data;
using StoreDataProject.Models;

namespace StoreDataProject.Services
{
    public class ReportService
    {
        public DB DB { get; set; }

        public ReportService(DB db)
        {
            DB = db;
        }

        public void DisplayReport()
        {
            DisplayProducts();
            PrintSeparator();
            Console.WriteLine();

            DisplayCustomers();
            PrintSeparator();
            Console.WriteLine();

            DisplayEmployees();
            PrintSeparator();
            Console.WriteLine();

            DisplayOrders();
            PrintSeparator();
            Console.WriteLine();
        }

        public void DisplayProducts()
        {
            Console.WriteLine($"PRODUCTS ({DB.Products.Items.Count} items):");
            PrintSeparator();

            foreach (var product in DB.Products.Items)
            {
                var categoryIds = DB.ProductCategories.Items
                    .Where(pc => pc.ProductId == product.Id)
                    .Select(pc => pc.CategoryId)
                    .ToHashSet();

                var categories = DB.Categories.Items
                    .Where(c => categoryIds.Contains(c.Id))
                    .Select(c => c.Name)
                    .ToList();

                var formattedCategories = categories.Count > 0
                    ? string.Join(", ", categories)
                    : "None";

                PrintHeader($"{product.Name}[{product.Id}]");
                Console.WriteLine($"Description: {product.Description}");
                Console.WriteLine($"Categories: {formattedCategories}");
                Console.WriteLine($"Price: ₴{product.Price:F2}");

                Console.WriteLine();
            }
        }

        public void DisplayCustomers()
        {
            Console.WriteLine($"CUSTOMERS ({DB.Customers.Items.Count} items):");
            PrintSeparator();

            foreach (var customer in DB.Customers.Items)
            {
                var orders = DB.Orders.Items
                    .Where(o => o.CustomerId == customer.Id)
                    .ToList();

                PrintHeader($"{customer.Name}[{customer.Id}]");
                Console.WriteLine($"Balance: ₴{customer.Balance:F2}");

                Console.WriteLine($"\nOrders ({orders.Count} items):");
                PrintList(orders);

                Console.WriteLine();
            }
        }

        public void DisplayEmployees()
        {
            Console.WriteLine($"EMPLOYEES ({DB.Employees.Items.Count} items):");
            PrintSeparator();

            foreach (var employee in DB.Employees.Items)
            {
                var chief = employee.ChiefId.HasValue
                    ? DB.Employees.GetById(employee.ChiefId.Value)
                    : null;

                var orders = DB.Orders.Items
                    .Where(o => o.EmployeeId == employee.Id)
                    .ToList();

                PrintHeader($"{employee.Name}[{employee.Id}]");
                Console.WriteLine($"Position: {employee.Position}");
                Console.WriteLine($"Chief: {(chief is not null ? $"{chief?.Name}[{chief?.Id}]" : "None")}");

                Console.WriteLine($"\nOrders ({orders.Count} items):");
                PrintList(orders);

                Console.WriteLine();
            }
        }

        public void DisplayOrders()
        {
            Console.WriteLine($"ORDERS ({DB.Orders.Items.Count} items):");
            PrintSeparator();

            foreach (var order in DB.Orders.Items)
            {
                var customer = DB.Customers.GetById(order.CustomerId);
                var employee = DB.Employees.GetById(order.EmployeeId);

                var orderProducts = DB.OrderProducts.Items
                    .Where(op => op.OrderId == order.Id)
                    .ToList();

                PrintHeader($"Order #{order.Id}");
                Console.WriteLine($"Customer: {customer.Name}[{customer.Id}]");
                Console.WriteLine($"Employee: {employee.Name}[{employee.Id}]");

                Console.WriteLine($"\nProducts ({orderProducts.Count} items):");
                PrintList(orderProducts);

                Console.WriteLine();
            }
        }

        public void PrintHeader(string title)
        {
            Console.WriteLine(title);
            Console.WriteLine(new string('-', title.Length));
        }

        public void PrintSeparator()
        {
            Console.WriteLine(new string('-', 100));
        }

        public void PrintList<T>(IEnumerable<T> items)
        {
            string output = string.Join(Environment.NewLine, items.Select(i => $" - {i}"));

            Console.WriteLine(output);
        }
    }
}
