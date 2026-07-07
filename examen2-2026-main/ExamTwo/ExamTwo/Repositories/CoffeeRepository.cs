using ExamTwo.Models;

namespace ExamTwo.Repositories
{
    public interface ICoffeeRepository
    {
        IReadOnlyList<Coffee> GetAll();
        Coffee? GetByName(string name);
        bool TryDecreaseStock(string name, int quantity);
    }

    public class CoffeeRepository : ICoffeeRepository
    {
        private readonly object _lock = new();

        private readonly List<Coffee> _coffees = new()
        {
            new Coffee("Americano", 950, 10),
            new Coffee("Cappuccino", 1200, 8),
            new Coffee("Lates", 1350, 10),
            new Coffee("Mocaccino", 1500, 15),
        };

        public IReadOnlyList<Coffee> GetAll()
        {
            lock (_lock)
            {
                return _coffees.Select(c => new Coffee(c.Name, c.Price, c.Stock)).ToList();
            }
        }

        public Coffee? GetByName(string name)
        {
            lock (_lock)
            {
                var coffee = _coffees.FirstOrDefault(c => c.Name == name);
                return coffee == null ? null : new Coffee(coffee.Name, coffee.Price, coffee.Stock);
            }
        }

        public bool TryDecreaseStock(string name, int quantity)
        {
            lock (_lock)
            {
                var coffee = _coffees.FirstOrDefault(c => c.Name == name);
                if (coffee == null || quantity <= 0 || coffee.Stock < quantity)
                {
                    return false;
                }

                coffee.Stock -= quantity;
                return true;
            }
        }
    }
}
