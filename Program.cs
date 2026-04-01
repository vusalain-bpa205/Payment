namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Payment payment = new Payment();
           CashPayment cashPayment = new CashPayment();
           CreditCardPayment creditCardPayment = new CreditCardPayment();
            CryptoPayment cryptoPayment = new CryptoPayment();
            payment.Pay();
            payment.Refund();
            cashPayment.Pay();
            creditCardPayment.Refund();
            creditCardPayment.Pay();
            cryptoPayment.Refund();
            cryptoPayment.Pay();
        }
        
    }
}
