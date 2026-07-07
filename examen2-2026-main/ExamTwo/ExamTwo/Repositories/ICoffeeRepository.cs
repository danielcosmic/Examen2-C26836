using ExamTwo.Models;

namespace ExamTwo.Repositories
{
    public interface ICoffeeRepository
    {
        IReadOnlyList<Coffee> GetAll();
        Coffee? GetByName(string name);
        bool TryDecreaseStock(string name, int quantity);
    }
}
