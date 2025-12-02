public class SberbankOnlinePayment : PaymentStrategy
{
    public override void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата Сбербанк Онлайн: {amount} руб.");
    }
}