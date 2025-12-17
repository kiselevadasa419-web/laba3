using System;

public class StandardOrderProcessing : OrderProcessing
{
    protected override void SelectDelivery() 
    {
        Console.WriteLine("4. Доставка: стандартная");
    }
    
    protected override void ProcessPayment() 
    {
        Console.WriteLine("5. Оплата: при получении");
    }
    
    protected override void ArrangeDelivery() 
    {
        Console.WriteLine("6. Передано в доставку");
        Console.WriteLine("7. Ожидайте доставку 3-5 дней");
    }
}