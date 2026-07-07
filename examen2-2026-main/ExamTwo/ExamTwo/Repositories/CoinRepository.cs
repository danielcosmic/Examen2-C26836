using ExamTwo.Models;

namespace ExamTwo.Repositories
{
    public interface ICoinRepository
    {
        IReadOnlyList<CoinDenomination> GetAll();
        bool HasAnyCoins();
        bool TryTakeChange(IReadOnlyList<(int Denomination, int Count)> breakdown);
    }

    public class CoinRepository : ICoinRepository
    {
        private readonly object _lock = new();

        private readonly List<CoinDenomination> _coins = new()
        {
            new CoinDenomination(500, 20),
            new CoinDenomination(100, 30),
            new CoinDenomination(50, 50),
            new CoinDenomination(25, 25),
        };

        public IReadOnlyList<CoinDenomination> GetAll()
        {
            lock (_lock)
            {
                return _coins.Select(c => new CoinDenomination(c.Value, c.Stock)).ToList();
            }
        }

        public bool HasAnyCoins()
        {
            lock (_lock)
            {
                return _coins.Any(c => c.Stock > 0);
            }
        }

        public bool TryTakeChange(IReadOnlyList<(int Denomination, int Count)> breakdown)
        {
            lock (_lock)
            {
                foreach (var item in breakdown)
                {
                    var coin = _coins.FirstOrDefault(c => c.Value == item.Denomination);
                    if (coin == null || coin.Stock < item.Count)
                    {
                        return false;
                    }
                }

                foreach (var item in breakdown)
                {
                    var coin = _coins.First(c => c.Value == item.Denomination);
                    coin.Stock -= item.Count;
                }

                return true;
            }
        }
    }
}
