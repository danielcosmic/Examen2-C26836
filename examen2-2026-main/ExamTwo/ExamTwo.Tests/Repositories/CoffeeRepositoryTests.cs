using ExamTwo.Repositories;

namespace ExamTwo.Tests.Repositories
{
    public class CoffeeRepositoryTests
    {
        private CoffeeRepository _repository = null!;

        [SetUp]
        public void SetUp()
        {
            _repository = new CoffeeRepository();
        }

        [Test]
        public void GetAll_ReturnsInitialSeedData()
        {
            var coffees = _repository.GetAll();

            Assert.That(coffees, Has.Count.EqualTo(4));
            Assert.Multiple(() =>
            {
                Assert.That(coffees.Single(c => c.Name == "Americano"), Has.Property("Price").EqualTo(950).And.Property("Stock").EqualTo(10));
                Assert.That(coffees.Single(c => c.Name == "Cappuccino"), Has.Property("Price").EqualTo(1200).And.Property("Stock").EqualTo(8));
                Assert.That(coffees.Single(c => c.Name == "Lates"), Has.Property("Price").EqualTo(1350).And.Property("Stock").EqualTo(10));
                Assert.That(coffees.Single(c => c.Name == "Mocaccino"), Has.Property("Price").EqualTo(1500).And.Property("Stock").EqualTo(15));
            });
        }

        [Test]
        public void GetByName_UnknownCoffee_ReturnsNull()
        {
            Assert.That(_repository.GetByName("Espresso"), Is.Null);
        }

        [Test]
        public void TryDecreaseStock_WithEnoughStock_DecreasesAndReturnsTrue()
        {
            var result = _repository.TryDecreaseStock("Americano", 3);

            Assert.That(result, Is.True);
            Assert.That(_repository.GetByName("Americano")!.Stock, Is.EqualTo(7));
        }

        [Test]
        public void TryDecreaseStock_MoreThanAvailable_ReturnsFalseAndDoesNotMutate()
        {
            var result = _repository.TryDecreaseStock("Cappuccino", 100);

            Assert.That(result, Is.False);
            Assert.That(_repository.GetByName("Cappuccino")!.Stock, Is.EqualTo(8));
        }

        [Test]
        public void TryDecreaseStock_UnknownCoffee_ReturnsFalse()
        {
            Assert.That(_repository.TryDecreaseStock("Espresso", 1), Is.False);
        }

        [Test]
        public void TryDecreaseStock_NonPositiveQuantity_ReturnsFalse()
        {
            Assert.That(_repository.TryDecreaseStock("Americano", 0), Is.False);
        }
    }
}
