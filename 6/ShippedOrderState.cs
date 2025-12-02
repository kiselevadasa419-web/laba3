using System;

public class ShippedOrderState : IOrderState
{
    public void ProcessOrder(Order order)
    {
        Console.WriteLine("Заказ отправлен...");
        Console.WriteLine("Отслеживание доставки...");
        order.SetState(new DeliveredOrderState());
    }
    
    public string GetStatus()
    {
        return "Отправлен";
    }
}