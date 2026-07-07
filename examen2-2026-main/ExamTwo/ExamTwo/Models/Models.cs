namespace ExamTwo.Models
{
    public class Coffee
    {
        public string Name { get; }
        public int Price { get; }
        public int Stock { get; set; }

        public Coffee(string name, int price, int stock)
        {
            Name = name;
            Price = price;
            Stock = stock;
        }
    }

    public class CoinDenomination
    {
        public int Value { get; }
        public int Stock { get; set; }

        public CoinDenomination(int value, int stock)
        {
            Value = value;
            Stock = stock;
        }
    }

    public record ChangeBreakdownItem(int Denomination, int Count);
}
