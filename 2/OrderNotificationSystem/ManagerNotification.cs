using System;

public class ManagerNotification : IObserver
{
    public void Update(string status)
    {
        Console.WriteLine($"Менеджер уведомлен: статус заказа - {status}");
    }
}