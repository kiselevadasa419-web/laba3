using System;

public class DeliveredOrderState : IOrderState
{
    public void ProcessOrder(Order order)
    {
        Console.WriteLine("Заказ уже доставлен!");
        Console.WriteLine("Невозможно обработать дальше");
    }
    
    public string GetStatus()
    {
        return "Доставлен";
    }
}