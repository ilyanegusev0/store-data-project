using StoreDataProject.Data;
using StoreDataProject.Models;
using StoreDataProject.Utils;

namespace StoreDataProject.Services
{
    public class StoreService
    {
        public DB DB { get; set; }

        public StoreService(DB db)
        {
            DB = db;
        }

        // PRODUCTS

        public List<Product> GetAllProducts()
        {
            return DB.Products.Items.ToList();
        }

        public List<Category> GetProductCategories(int productId)
        {
            GetProductOrThrow(productId);

            var categoryIds = DB.ProductCategories.Items
                .Where(pc => pc.ProductId == productId)
                .Select(pc => pc.CategoryId)
                .ToHashSet();

            return DB.Categories.Items
                .Where(c => categoryIds.Contains(c.Id))
                .ToList();
        }

        public Product GetProductOrThrow(int productId)
        {
            var product = DB.Products.GetById(productId);

            if (product is null)
                throw new ArgumentException($"Product #{productId} does not exist", nameof(productId));

            return product;
        }

        public void AddProduct(string name, decimal price, string description, IEnumerable<int> categoryIds)
        {
            ValidationHelper.EnsureNotEmpty(ref name, "Product name cannot be empty", nameof(name));
            ValidationHelper.EnsureNonNegative(price, "Product price cannot be negative", nameof(price));
            ValidationHelper.EnsureNotEmpty(ref description, "Product description cannot be empty", nameof(description));

            var categorySet = new HashSet<int>(categoryIds ?? Enumerable.Empty<int>());

            foreach (var categoryId in categorySet)
                GetCategoryOrThrow(categoryId);

            var product = new Product(name, price, description);
            DB.Products.AddItem(product);

            foreach (var categoryId in categorySet)
            {
                var productCategory = new ProductCategory(product.Id, categoryId);
                DB.ProductCategories.AddItem(productCategory);
            }
        }

        public void DeleteProduct(int productId)
        {
            var product = GetProductOrThrow(productId);

            var productCategories = DB.ProductCategories.Items
                .Where(pc => pc.ProductId == productId)
                .ToList();

            foreach (var pc in productCategories)
                DB.ProductCategories.RemoveById(pc.Id);

            DB.Products.RemoveById(productId);
        }

        public void UpdateProductName(int productId, string name)
        {
            ValidationHelper.EnsureNotEmpty(ref name, "Product name cannot be empty", nameof(name));

            var product = GetProductOrThrow(productId);
            product.Name = name;
        }

        public void UpdateProductPrice(int productId, decimal price)
        {
            ValidationHelper.EnsureNonNegative(price, "Product price cannot be negative", nameof(price));

            var product = GetProductOrThrow(productId);
            product.Price = price;
        }

        public void UpdateProductDescription(int productId, string description)
        {
            ValidationHelper.EnsureNotEmpty(ref description, "Product description cannot be empty", nameof(description));

            var product = GetProductOrThrow(productId);
            product.Description = description;
        }

        // PRODUCT CATEGORIES

        public void AddProductCategory(int productId, int categoryId)
        {
            var product = GetProductOrThrow(productId);
            var category = GetCategoryOrThrow(categoryId);

            bool exists = DB.ProductCategories.Items.Any(pc => pc.ProductId == productId && pc.CategoryId == categoryId);

            if (exists)
                throw new ArgumentException($"Product #{productId} is already assigned to category #{categoryId}", nameof(categoryId));

            var productCategory = new ProductCategory(productId, categoryId);
            DB.ProductCategories.AddItem(productCategory);
        }

        public void RemoveProductCategory(int productId, int categoryId)
        {
            var product = GetProductOrThrow(productId);
            var category = GetCategoryOrThrow(categoryId);

            var productCategory = DB.ProductCategories.Items
                .FirstOrDefault(pc => pc.ProductId == productId && pc.CategoryId == categoryId);

            if (productCategory is null)
                throw new ArgumentException($"Product #{productId} is not assigned to category #{categoryId}", nameof(categoryId));

            DB.ProductCategories.RemoveById(productCategory.Id);
        }

        // CATEGORIES

        public List<Category> GetAllCategories()
        {
            return DB.Categories.Items.ToList();
        }

        public Category GetCategoryOrThrow(int categoryId)
        {
            var category = DB.Categories.GetById(categoryId);

            if (category is null)
                throw new ArgumentException($"Category #{categoryId} does not exist", nameof(categoryId));

            return category;
        }

        public void AddCategory(string name)
        {
            ValidationHelper.EnsureNotEmpty(ref name, "Category name cannot be empty", nameof(name));

            if (DB.Categories.Items.Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Category with name '{name}' already exists", nameof(name));

            var category = new Category(name);
            DB.Categories.AddItem(category);
        }

        // CUSTOMERS

        public List<Customer> GetAllCustomers()
        {
            return DB.Customers.Items.ToList();
        }

        public Customer GetCustomerOrThrow(int customerId)
        {
            var customer = DB.Customers.GetById(customerId);

            if (customer is null)
                throw new ArgumentException($"Customer #{customerId} does not exist", nameof(customerId));

            return customer;
        }

        public void AddCustomer(string name)
        {
            ValidationHelper.EnsureNotEmpty(ref name, "Customer name cannot be empty", nameof(name));

            var customer = new Customer(name);
            DB.Customers.AddItem(customer);
        }

        public void DepositToCustomerBalance(int customerId, decimal amount)
        {
            var customer = GetCustomerOrThrow(customerId);

            if (!customer.Deposit(amount))
                throw new ArgumentException("Deposit amount must be positive", nameof(amount));
        }

        public void WithdrawFromCustomerBalance(int customerId, decimal amount)
        {
            var customer = GetCustomerOrThrow(customerId);

            if (!customer.Withdraw(amount))
                throw new ArgumentException("Invalid amount or insufficient balance", nameof(amount));
        }


        // EMPLOYEES

        public List<Employee> GetAllEmployees()
        {
            return DB.Employees.Items.ToList();
        }

        public Employee GetEmployeeOrThrow(int employeeId)
        {
            var employee = DB.Employees.GetById(employeeId);

            if (employee is null)
                throw new ArgumentException($"Employee #{employeeId} does not exist", nameof(employeeId));

            return employee;
        }

        public void AddEmployee(string name, string position, int? chiefId = null)
        {
            ValidationHelper.EnsureNotEmpty(ref name, "Employee name cannot be empty", nameof(name));
            ValidationHelper.EnsureNotEmpty(ref position, "Employee position cannot be empty", nameof(position));

            if (chiefId.HasValue)
                GetEmployeeOrThrow(chiefId.Value);

            var employee = new Employee(name, position, chiefId);
            DB.Employees.AddItem(employee);
        }
    }
}
