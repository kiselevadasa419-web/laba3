using System;

public class ExpressOrderProcessing : OrderProcessing
{
    protected override void SelectDelivery() 
    {
        Console.WriteLine("4. Доставка: экспресс");
    }
    
    protected override void ProcessPayment() 
    {
        Console.WriteLine("5. Оплата: онлайн");
    }
    
    protected override void ArrangeDelivery() 
    {
        Console.WriteLine("6. Передано курьеру");
        Console.WriteLine("7. Курьер выехал");
    }
}