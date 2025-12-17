using System;

public class NewOrderState : IOrderState
{
    public void ProcessOrder(Order order)
    {
        Console.WriteLine("Обработка нового заказа...");
        order.SetState(new ProcessingOrderState());
    }
    
    public string GetStatus()
    {
        return "Новый";
    }
}