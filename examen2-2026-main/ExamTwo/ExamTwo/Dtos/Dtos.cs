using ExamTwo.Models;

namespace ExamTwo.Dtos
{
    public record CoffeeDto(string Name, int Price, int Stock);

    public record MachineStatusDto(bool IsOutOfService);

    public class PurchaseRequestDto
    {
        public List<OrderItemDto> Items { get; set; } = new();
        public PaymentDto Payment { get; set; } = new();
    }

    public class OrderItemDto
    {
        public string CoffeeName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class PaymentDto
    {
        public int TotalAmount { get; set; }
    }

    public record PurchaseResponseDto(string Message, int ChangeAmount, IReadOnlyList<ChangeBreakdownItem> ChangeBreakdown);
}
