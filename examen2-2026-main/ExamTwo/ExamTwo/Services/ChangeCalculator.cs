using ExamTwo.Models;

namespace ExamTwo.Services
{
    public interface IChangeCalculator
    {
        bool TryCalculate(int amount, IReadOnlyList<CoinDenomination> available, out List<ChangeBreakdownItem> breakdown);
    }

    public class GreedyChangeCalculator : IChangeCalculator
    {
        public bool TryCalculate(int amount, IReadOnlyList<CoinDenomination> available, out List<ChangeBreakdownItem> breakdown)
        {
            breakdown = new List<ChangeBreakdownItem>();
            var remaining = amount;

            foreach (var coin in available.OrderByDescending(c => c.Value))
            {
                if (remaining <= 0)
                {
                    break;
                }

                var count = Math.Min(remaining / coin.Value, coin.Stock);
                if (count > 0)
                {
                    breakdown.Add(new ChangeBreakdownItem(coin.Value, count));
                    remaining -= coin.Value * count;
                }
            }

            return remaining == 0;
        }
    }
}
