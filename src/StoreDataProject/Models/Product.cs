using StoreDataProject.Interfaces;

namespace StoreDataProject.Models
{
    public class Product : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }

        public Product(string name, decimal price, string description)
        {
            Name = name;
            Price = price;
            Description = description;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Name: {Name} | Price: ₴{Price:F2} | Description: {Description}";
        }
    }
}
