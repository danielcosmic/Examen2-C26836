using ExamTwo.Dtos;
using ExamTwo.Exceptions;
using ExamTwo.Models;
using ExamTwo.Repositories;
using ExamTwo.Services;
using Moq;

namespace ExamTwo.Tests.Services
{
    public class CoffeeVendingServiceTests
    {
        private Mock<ICoffeeRepository> _coffeeRepository = null!;
        private Mock<ICoinRepository> _coinRepository = null!;
        private Mock<IChangeCalculator> _changeCalculator = null!;
        private CoffeeVendingService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _coffeeRepository = new Mock<ICoffeeRepository>();
            _coinRepository = new Mock<ICoinRepository>();
            _changeCalculator = new Mock<IChangeCalculator>();
            _service = new CoffeeVendingService(_coffeeRepository.Object, _coinRepository.Object, _changeCalculator.Object);
        }

        private static PurchaseRequestDto Request(int totalAmount, params (string Name, int Quantity)[] items)
        {
            return new PurchaseRequestDto
            {
                Items = items.Select(i => new OrderItemDto { CoffeeName = i.Name, Quantity = i.Quantity }).ToList(),
                Payment = new PaymentDto { TotalAmount = totalAmount },
            };
        }

        [Test]
        public void Buy_EmptyOrder_ThrowsEmptyOrderException()
        {
            var request = Request(1000);

            Assert.Throws<EmptyOrderException>(() => _service.Buy(request));
        }

        [Test]
        public void Buy_UnknownCoffee_ThrowsInsufficientStockException()
        {
            _coffeeRepository.Setup(r => r.GetByName("Espresso")).Returns((Coffee?)null);
            var request = Request(1000, ("Espresso", 1));

            Assert.Throws<InsufficientStockException>(() => _service.Buy(request));
        }

        [Test]
        public void Buy_QuantityGreaterThanStock_ThrowsInsufficientStockException()
        {
            _coffeeRepository.Setup(r => r.GetByName("Americano")).Returns(new Coffee("Americano", 950, 1));
            var request = Request(10000, ("Americano", 5));

            Assert.Throws<InsufficientStockException>(() => _service.Buy(request));
        }

        [Test]
        public void Buy_InsufficientPayment_ThrowsInsufficientPaymentException()
        {
            _coffeeRepository.Setup(r => r.GetByName("Americano")).Returns(new Coffee("Americano", 950, 10));
            var request = Request(500, ("Americano", 1));

            Assert.Throws<InsufficientPaymentException>(() => _service.Buy(request));
        }

        [Test]
        public void Buy_ExactPayment_ReturnsNoChangeAndSkipsCalculator()
        {
            _coffeeRepository.Setup(r => r.GetByName("Americano")).Returns(new Coffee("Americano", 950, 10));
            _coffeeRepository.Setup(r => r.TryDecreaseStock("Americano", 1)).Returns(true);
            var request = Request(950, ("Americano", 1));

            var result = _service.Buy(request);

            Assert.Multiple(() =>
            {
                Assert.That(result.ChangeAmount, Is.EqualTo(0));
                Assert.That(result.ChangeBreakdown, Is.Empty);
            });
            _changeCalculator.Verify(c => c.TryCalculate(It.IsAny<int>(), It.IsAny<IReadOnlyList<CoinDenomination>>(), out It.Ref<List<ChangeBreakdownItem>>.IsAny), Times.Never);
            _coffeeRepository.Verify(r => r.TryDecreaseStock("Americano", 1), Times.Once);
        }

        [Test]
        public void Buy_ChangeNotAvailable_ThrowsAndDoesNotMutateAnyStock()
        {
            _coffeeRepository.Setup(r => r.GetByName("Americano")).Returns(new Coffee("Americano", 950, 10));
            var breakdown = new List<ChangeBreakdownItem>();
            _changeCalculator
                .Setup(c => c.TryCalculate(50, It.IsAny<IReadOnlyList<CoinDenomination>>(), out breakdown))
                .Returns(false);
            var request = Request(1000, ("Americano", 1));

            Assert.Throws<ChangeNotAvailableException>(() => _service.Buy(request));

            _coffeeRepository.Verify(r => r.TryDecreaseStock(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _coinRepository.Verify(r => r.TryTakeChange(It.IsAny<IReadOnlyList<(int, int)>>()), Times.Never);
        }

        [Test]
        public void Buy_SuccessfulPurchaseWithChange_DecreasesStockAndCoinsAndReturnsBreakdown()
        {
            _coffeeRepository.Setup(r => r.GetByName("Americano")).Returns(new Coffee("Americano", 950, 10));
            _coffeeRepository.Setup(r => r.TryDecreaseStock("Americano", 2)).Returns(true);
            var breakdown = new List<ChangeBreakdownItem> { new(100, 1) };
            _changeCalculator
                .Setup(c => c.TryCalculate(100, It.IsAny<IReadOnlyList<CoinDenomination>>(), out breakdown))
                .Returns(true);
            _coinRepository.Setup(r => r.TryTakeChange(It.IsAny<IReadOnlyList<(int, int)>>())).Returns(true);
            var request = Request(2000, ("Americano", 2));

            var result = _service.Buy(request);

            Assert.Multiple(() =>
            {
                Assert.That(result.ChangeAmount, Is.EqualTo(100));
                Assert.That(result.ChangeBreakdown, Is.EqualTo(new[] { new ChangeBreakdownItem(100, 1) }));
                Assert.That(result.Message, Does.Contain("100"));
            });
            _coffeeRepository.Verify(r => r.TryDecreaseStock("Americano", 2), Times.Once);
            _coinRepository.Verify(r => r.TryTakeChange(It.Is<IReadOnlyList<(int, int)>>(b => b.Count == 1 && b[0].Item1 == 100 && b[0].Item2 == 1)), Times.Once);
        }
    }
}
