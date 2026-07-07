using ExamTwo.Dtos;
using ExamTwo.Exceptions;
using ExamTwo.Models;
using ExamTwo.Repositories;

namespace ExamTwo.Services
{
    public interface ICoffeeVendingService
    {
        PurchaseResponseDto Buy(PurchaseRequestDto request);
    }

    public class CoffeeVendingService : ICoffeeVendingService
    {
        private readonly ICoffeeRepository _coffeeRepository;
        private readonly ICoinRepository _coinRepository;
        private readonly IChangeCalculator _changeCalculator;
        private readonly object _lock = new();

        public CoffeeVendingService(ICoffeeRepository coffeeRepository, ICoinRepository coinRepository, IChangeCalculator changeCalculator)
        {
            _coffeeRepository = coffeeRepository;
            _coinRepository = coinRepository;
            _changeCalculator = changeCalculator;
        }

        public PurchaseResponseDto Buy(PurchaseRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                throw new EmptyOrderException();
            }

            lock (_lock)
            {
                var validatedItems = new List<(Coffee Coffee, int Quantity)>();
                foreach (var item in request.Items)
                {
                    var coffee = _coffeeRepository.GetByName(item.CoffeeName);
                    if (coffee == null || item.Quantity <= 0 || coffee.Stock < item.Quantity)
                    {
                        throw new InsufficientStockException(item.CoffeeName);
                    }
                    validatedItems.Add((coffee, item.Quantity));
                }

                var totalCost = validatedItems.Sum(v => v.Coffee.Price * v.Quantity);
                if (request.Payment.TotalAmount < totalCost)
                {
                    throw new InsufficientPaymentException();
                }

                var changeAmount = request.Payment.TotalAmount - totalCost;
                var breakdown = new List<ChangeBreakdownItem>();

                if (changeAmount > 0 && !_changeCalculator.TryCalculate(changeAmount, _coinRepository.GetAll(), out breakdown))
                {
                    throw new ChangeNotAvailableException();
                }

                foreach (var (coffee, quantity) in validatedItems)
                {
                    _coffeeRepository.TryDecreaseStock(coffee.Name, quantity);
                }

                if (breakdown.Count > 0)
                {
                    _coinRepository.TryTakeChange(breakdown.Select(b => (b.Denomination, b.Count)).ToList());
                }

                return new PurchaseResponseDto(BuildMessage(changeAmount, breakdown), changeAmount, breakdown);
            }
        }

        private static string BuildMessage(int changeAmount, List<ChangeBreakdownItem> breakdown)
        {
            if (changeAmount == 0)
            {
                return "Compra realizada con éxito. No hay vuelto.";
            }

            var lines = breakdown.Select(b => $"{b.Count} moneda{(b.Count > 1 ? "s" : "")} de {b.Denomination}");
            return $"Su vuelto es de {changeAmount} colones.{Environment.NewLine}Desglose:{Environment.NewLine}{string.Join(Environment.NewLine, lines)}";
        }
    }
}
