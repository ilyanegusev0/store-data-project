using StoreDataProject.Interfaces;

namespace StoreDataProject.Models
{
    public class Order : IEntity
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }

        public Order(int customerId, int employeeId)
        {
            CustomerId = customerId;
            EmployeeId = employeeId;
        }

        public override string ToString()
        {
            return $"ID: {Id} | CustomerId: {CustomerId} | EmployeeId: {EmployeeId}";
        }
    }
}
