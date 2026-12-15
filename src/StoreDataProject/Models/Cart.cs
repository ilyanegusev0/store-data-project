using StoreDataProject.Interfaces;

namespace StoreDataProject.Models
{
    public class Cart : IEntity
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }

        public Cart(int customerId)
        {
            CustomerId = customerId;
        }

        public override string ToString()
        {
            return $"ID: {Id} | CustomerId: {CustomerId}";
        }
    }
}
