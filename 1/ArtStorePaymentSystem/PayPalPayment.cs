public class PayPalPayment : PaymentStrategy
{
    public override void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата PayPal: {amount} руб.");
    }
}