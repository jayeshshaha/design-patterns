namespace App.Behavioral.Strategy
{
    public interface IPayment
    {
        void Pay(int amount);
    }


    public class CreditCardPayment : IPayment
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Paid {amount} using Credit Card.");
        }
    }

    public class PayPalPayment : IPayment
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Paid {amount} using PayPal.");
        }
    }

    public class PaymentContext
    {
        private readonly IPayment _paymentStrategy;
        public PaymentContext(IPayment paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }
        public void ExecutePayment(int amount)
        {
            _paymentStrategy.Pay(amount);
        }
    }

    internal class StrategyEg
    {
        public static void Run()
        {
            PaymentContext context = new PaymentContext(new CreditCardPayment());
            context.ExecutePayment(100);
            context = new PaymentContext(new PayPalPayment());
            context.ExecutePayment(200);
        }
    }
}
