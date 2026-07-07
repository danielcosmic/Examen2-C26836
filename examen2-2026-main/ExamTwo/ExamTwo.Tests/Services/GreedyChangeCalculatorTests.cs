using ExamTwo.Models;
using ExamTwo.Services;

namespace ExamTwo.Tests.Services
{
    public class GreedyChangeCalculatorTests
    {
        private readonly GreedyChangeCalculator _calculator = new();

        private static List<CoinDenomination> DefaultCoins() => new()
        {
            new CoinDenomination(500, 20),
            new CoinDenomination(100, 30),
            new CoinDenomination(50, 50),
            new CoinDenomination(25, 25),
        };

        [Test]
        public void TryCalculate_650_ReturnsExpectedBreakdown()
        {
            var possible = _calculator.TryCalculate(650, DefaultCoins(), out var breakdown);

            Assert.That(possible, Is.True);
            Assert.That(breakdown, Is.EqualTo(new[]
            {
                new ChangeBreakdownItem(500, 1),
                new ChangeBreakdownItem(100, 1),
                new ChangeBreakdownItem(50, 1),
            }));
        }

        [Test]
        public void TryCalculate_ZeroAmount_ReturnsTrueWithEmptyBreakdown()
        {
            var possible = _calculator.TryCalculate(0, DefaultCoins(), out var breakdown);

            Assert.That(possible, Is.True);
            Assert.That(breakdown, Is.Empty);
        }

        [Test]
        public void TryCalculate_AmountNotRepresentable_ReturnsFalse()
        {
            var coins = new List<CoinDenomination> { new(500, 1) };

            var possible = _calculator.TryCalculate(10, coins, out _);

            Assert.That(possible, Is.False);
        }

        [Test]
        public void TryCalculate_RespectsLimitedStockOfADenomination()
        {
            var coins = new List<CoinDenomination>
            {
                new(500, 0),
                new(100, 5),
                new(50, 5),
            };

            var possible = _calculator.TryCalculate(500, coins, out var breakdown);

            Assert.That(possible, Is.True);
            Assert.That(breakdown, Is.EqualTo(new[]
            {
                new ChangeBreakdownItem(100, 5),
            }));
        }
    }
}
