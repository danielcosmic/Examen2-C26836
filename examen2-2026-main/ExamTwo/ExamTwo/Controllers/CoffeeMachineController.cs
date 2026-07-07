using ExamTwo.Dtos;
using ExamTwo.Exceptions;
using ExamTwo.Repositories;
using ExamTwo.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamTwo.Controllers
{
    [ApiController]
    public class CoffeeMachineController : ControllerBase
    {
        private readonly ICoffeeRepository _coffeeRepository;
        private readonly ICoinRepository _coinRepository;
        private readonly ICoffeeVendingService _vendingService;

        public CoffeeMachineController(
            ICoffeeRepository coffeeRepository,
            ICoinRepository coinRepository,
            ICoffeeVendingService vendingService)
        {
            _coffeeRepository = coffeeRepository;
            _coinRepository = coinRepository;
            _vendingService = vendingService;
        }

        [HttpGet("coffees")]
        public ActionResult<IEnumerable<CoffeeDto>> GetCoffees()
        {
            var coffees = _coffeeRepository.GetAll()
                .Select(c => new CoffeeDto(c.Name, c.Price, c.Stock));

            return Ok(coffees);
        }

        [HttpGet("machine-status")]
        public ActionResult<MachineStatusDto> GetMachineStatus()
        {
            return Ok(new MachineStatusDto(!_coinRepository.HasAnyCoins()));
        }

        [HttpPost("buyCoffee")]
        public ActionResult<PurchaseResponseDto> BuyCoffee([FromBody] PurchaseRequestDto request)
        {
            try
            {
                return Ok(_vendingService.Buy(request));
            }
            catch (EmptyOrderException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InsufficientStockException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InsufficientPaymentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ChangeNotAvailableException ex)
            {
                return StatusCode(StatusCodes.Status422UnprocessableEntity, ex.Message);
            }
        }
    }
}
