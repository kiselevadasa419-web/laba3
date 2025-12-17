using System;

public class ClientNotification : IObserver
{
    public void Update(string status)
    {
        Console.WriteLine($"Клиент уведомлен: статус заказа - {status}");
    }
}