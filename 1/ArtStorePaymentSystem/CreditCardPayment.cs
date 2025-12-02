public class CreditCardPayment : PaymentStrategy
{
    public override void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата картой: {amount} руб.");
    }
}