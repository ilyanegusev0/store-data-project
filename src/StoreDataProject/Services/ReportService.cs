namespace StoreDataProject.Services
{
    public class ReportService
    {
        public StoreService StoreService { get; set; }
        public OrderService OrderService { get; set; }

        public ReportService(StoreService storeService, OrderService orderService)
        {
            StoreService = storeService;
            OrderService = orderService;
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
            var products = StoreService.GetAllProducts();

            Console.WriteLine($"PRODUCTS ({products.Count} items):");
            PrintSeparator();

            foreach (var product in products)
            {
                var categories = StoreService.GetProductCategories(product.Id)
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
            var customers = StoreService.GetAllCustomers();

            Console.WriteLine($"CUSTOMERS ({customers.Count} items):");
            PrintSeparator();

            foreach (var customer in customers)
            {
                var orders = OrderService.GetCustomerOrdersOrThrow(customer.Id);

                PrintHeader($"{customer.Name}[{customer.Id}]");
                Console.WriteLine($"Balance: ₴{customer.Balance:F2}");

                Console.WriteLine($"\nOrders ({orders.Count} items):");
                PrintList(orders);

                Console.WriteLine();
            }
        }

        public void DisplayEmployees()
        {
            var employees = StoreService.GetAllEmployees();

            Console.WriteLine($"EMPLOYEES ({employees.Count} items):");
            PrintSeparator();

            foreach (var employee in employees)
            {
                var chief = employee.ChiefId.HasValue
                    ? StoreService.GetEmployeeOrThrow(employee.ChiefId.Value)
                    : null;

                var orders = OrderService.GetEmployeeOrdersOrThrow(employee.Id);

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
            var orders = OrderService.GetAllOrders();

            Console.WriteLine($"ORDERS ({orders.Count} items):");
            PrintSeparator();

            foreach (var order in orders)
            {
                var customer = StoreService.GetCustomerOrThrow(order.CustomerId);
                var employee = StoreService.GetEmployeeOrThrow(order.EmployeeId);

                var orderProducts = OrderService.GetOrderProductsOrThrow(order.Id);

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
