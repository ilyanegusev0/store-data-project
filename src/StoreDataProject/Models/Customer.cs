using StoreDataProject.Interfaces;

namespace StoreDataProject.Models
{
    public class Customer : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }

        public Customer(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Name: {Name}";
        }

        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
                return false;

            Balance += amount;

            return true;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || Balance < amount)
                return false;

            Balance -= amount;

            return true;
        }
    }
}
