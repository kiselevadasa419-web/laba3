using System;

public class ProcessingOrderState : IOrderState
{
    public void ProcessOrder(Order order)
    {
        Console.WriteLine("Заказ в обработке...");
        Console.WriteLine("Проверка наличия товара...");
        Console.WriteLine("Подготовка к отправке...");
        order.SetState(new ShippedOrderState());
    }
    
    public string GetStatus()
    {
        return "В обработке";
    }
}