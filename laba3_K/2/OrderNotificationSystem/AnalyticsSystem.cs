using System;

public class AnalyticsSystem : IObserver
{
    public void Update(string status)
    {
        Console.WriteLine($"Аналитическая система: статус заказа - {status}");
    }
}