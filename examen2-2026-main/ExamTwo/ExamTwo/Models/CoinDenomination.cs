namespace ExamTwo.Models
{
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
}
