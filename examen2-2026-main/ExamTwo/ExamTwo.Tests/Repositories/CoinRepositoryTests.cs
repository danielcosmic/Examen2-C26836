using ExamTwo.Repositories;

namespace ExamTwo.Tests.Repositories
{
    public class CoinRepositoryTests
    {
        private CoinRepository _repository = null!;

        [SetUp]
        public void SetUp()
        {
            _repository = new CoinRepository();
        }

        [Test]
        public void GetAll_ReturnsInitialSeedData()
        {
            var coins = _repository.GetAll();

            Assert.That(coins, Has.Count.EqualTo(4));
            Assert.Multiple(() =>
            {
                Assert.That(coins.Single(c => c.Value == 500).Stock, Is.EqualTo(20));
                Assert.That(coins.Single(c => c.Value == 100).Stock, Is.EqualTo(30));
                Assert.That(coins.Single(c => c.Value == 50).Stock, Is.EqualTo(50));
                Assert.That(coins.Single(c => c.Value == 25).Stock, Is.EqualTo(25));
            });
        }

        [Test]
        public void HasAnyCoins_WithSeedData_ReturnsTrue()
        {
            Assert.That(_repository.HasAnyCoins(), Is.True);
        }

        [Test]
        public void TryTakeChange_WithEnoughCoins_DecreasesAndReturnsTrue()
        {
            var result = _repository.TryTakeChange(new (int, int)[] { (500, 1), (100, 1), (50, 1) });

            Assert.That(result, Is.True);
            Assert.Multiple(() =>
            {
                Assert.That(_repository.GetAll().Single(c => c.Value == 500).Stock, Is.EqualTo(19));
                Assert.That(_repository.GetAll().Single(c => c.Value == 100).Stock, Is.EqualTo(29));
                Assert.That(_repository.GetAll().Single(c => c.Value == 50).Stock, Is.EqualTo(49));
            });
        }

        [Test]
        public void TryTakeChange_NotEnoughOfOneDenomination_ReturnsFalseAndDoesNotMutateAny()
        {
            var result = _repository.TryTakeChange(new (int, int)[] { (500, 1), (25, 100) });

            Assert.That(result, Is.False);
            Assert.Multiple(() =>
            {
                Assert.That(_repository.GetAll().Single(c => c.Value == 500).Stock, Is.EqualTo(20));
                Assert.That(_repository.GetAll().Single(c => c.Value == 25).Stock, Is.EqualTo(25));
            });
        }

        [Test]
        public void TryTakeChange_UnknownDenomination_ReturnsFalse()
        {
            Assert.That(_repository.TryTakeChange(new (int, int)[] { (1000, 1) }), Is.False);
        }

        [Test]
        public void HasAnyCoins_WhenAllStocksDepleted_ReturnsFalse()
        {
            _repository.TryTakeChange(new (int, int)[] { (500, 20) });
            _repository.TryTakeChange(new (int, int)[] { (100, 30) });
            _repository.TryTakeChange(new (int, int)[] { (50, 50) });
            _repository.TryTakeChange(new (int, int)[] { (25, 25) });

            Assert.That(_repository.HasAnyCoins(), Is.False);
        }
    }
}
