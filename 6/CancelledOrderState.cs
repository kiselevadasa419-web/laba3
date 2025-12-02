using System;

public class CancelledOrderState : IOrderState
{
    public void ProcessOrder(Order order)
    {
        Console.WriteLine("Заказ отменен!");
        Console.WriteLine("Невозможно обработать отмененный заказ");
    }
    
    public string GetStatus()
    {
        return "Отменен";
    }
}