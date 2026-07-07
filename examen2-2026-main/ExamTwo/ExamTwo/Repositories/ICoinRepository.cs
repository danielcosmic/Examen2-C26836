using ExamTwo.Models;

namespace ExamTwo.Repositories
{
    public interface ICoinRepository
    {
        IReadOnlyList<CoinDenomination> GetAll();
        bool HasAnyCoins();
        bool TryTakeChange(IReadOnlyList<(int Denomination, int Count)> breakdown);
    }
}
