public class CashOnDeliveryPayment : PaymentStrategy
{
    public override void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата при получении: {amount} руб.");
    }
}