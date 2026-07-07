using ExamTwo.Controllers;
using ExamTwo.Dtos;
using ExamTwo.Exceptions;
using ExamTwo.Models;
using ExamTwo.Repositories;
using ExamTwo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ExamTwo.Tests.Controllers
{
    public class CoffeeMachineControllerTests
    {
        private Mock<ICoffeeRepository> _coffeeRepository = null!;
        private Mock<ICoinRepository> _coinRepository = null!;
        private Mock<ICoffeeVendingService> _vendingService = null!;
        private CoffeeMachineController _controller = null!;

        [SetUp]
        public void SetUp()
        {
            _coffeeRepository = new Mock<ICoffeeRepository>();
            _coinRepository = new Mock<ICoinRepository>();
            _vendingService = new Mock<ICoffeeVendingService>();
            _controller = new CoffeeMachineController(_coffeeRepository.Object, _coinRepository.Object, _vendingService.Object);
        }

        [Test]
        public void GetCoffees_ReturnsOkWithMappedDtos()
        {
            _coffeeRepository.Setup(r => r.GetAll()).Returns(new List<Coffee> { new("Americano", 950, 10) });

            var result = _controller.GetCoffees();

            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            var coffees = (IEnumerable<CoffeeDto>)okResult!.Value!;
            Assert.That(coffees.Single(), Is.EqualTo(new CoffeeDto("Americano", 950, 10)));
        }

        [Test]
        public void GetMachineStatus_NoCoinsLeft_ReturnsIsOutOfServiceTrue()
        {
            _coinRepository.Setup(r => r.HasAnyCoins()).Returns(false);

            var result = _controller.GetMachineStatus();

            var okResult = result.Result as OkObjectResult;
            Assert.That(((MachineStatusDto)okResult!.Value!).IsOutOfService, Is.True);
        }

        [Test]
        public void GetMachineStatus_HasCoins_ReturnsIsOutOfServiceFalse()
        {
            _coinRepository.Setup(r => r.HasAnyCoins()).Returns(true);

            var result = _controller.GetMachineStatus();

            var okResult = result.Result as OkObjectResult;
            Assert.That(((MachineStatusDto)okResult!.Value!).IsOutOfService, Is.False);
        }

        [Test]
        public void BuyCoffee_Success_ReturnsOkWithResponse()
        {
            var response = new PurchaseResponseDto("ok", 0, new List<ChangeBreakdownItem>());
            _vendingService.Setup(s => s.Buy(It.IsAny<PurchaseRequestDto>())).Returns(response);

            var result = _controller.BuyCoffee(new PurchaseRequestDto());

            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult!.Value, Is.EqualTo(response));
        }

        [Test]
        public void BuyCoffee_EmptyOrder_ReturnsBadRequest()
        {
            _vendingService.Setup(s => s.Buy(It.IsAny<PurchaseRequestDto>())).Throws(new EmptyOrderException());

            var result = _controller.BuyCoffee(new PurchaseRequestDto());

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public void BuyCoffee_InsufficientStock_ReturnsBadRequest()
        {
            _vendingService.Setup(s => s.Buy(It.IsAny<PurchaseRequestDto>())).Throws(new InsufficientStockException("Americano"));

            var result = _controller.BuyCoffee(new PurchaseRequestDto());

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public void BuyCoffee_InsufficientPayment_ReturnsBadRequest()
        {
            _vendingService.Setup(s => s.Buy(It.IsAny<PurchaseRequestDto>())).Throws(new InsufficientPaymentException());

            var result = _controller.BuyCoffee(new PurchaseRequestDto());

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public void BuyCoffee_ChangeNotAvailable_ReturnsUnprocessableEntity()
        {
            _vendingService.Setup(s => s.Buy(It.IsAny<PurchaseRequestDto>())).Throws(new ChangeNotAvailableException());

            var result = _controller.BuyCoffee(new PurchaseRequestDto());

            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult!.StatusCode, Is.EqualTo(StatusCodes.Status422UnprocessableEntity));
        }
    }
}
