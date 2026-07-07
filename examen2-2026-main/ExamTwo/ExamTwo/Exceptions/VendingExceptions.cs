namespace ExamTwo.Exceptions
{
    public class EmptyOrderException : Exception
    {
        public EmptyOrderException() : base("Orden vacía.") { }
    }

    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string coffeeName)
            : base($"No hay suficientes {coffeeName} en la máquina.") { }
    }

    public class InsufficientPaymentException : Exception
    {
        public InsufficientPaymentException() : base("Dinero insuficiente.") { }
    }

    public class ChangeNotAvailableException : Exception
    {
        public ChangeNotAvailableException() : base("Fallo al realizar la compra.") { }
    }
}
