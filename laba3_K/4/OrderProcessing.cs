using System;

public abstract class OrderProcessing
{
    // Шаблонный метод - определяет общий алгоритм
    public void ProcessOrder(string[] selectedProducts)
    {
        Console.WriteLine("\n=== Оформление заказа ===");
        ShowProducts(selectedProducts);
        Calculate();
        ApplyDiscount();
        SelectDelivery();
        ProcessPayment();
        ArrangeDelivery();
        Notify();
    }

    private void ShowProducts(string[] products)
    {
        Console.WriteLine("1. Выбранные товары:");
        foreach (var p in products)
            Console.WriteLine($"   - {p}");
    }

    private void Calculate()
    {
        Console.WriteLine("2. Расчет суммы");
    }

    private void ApplyDiscount()
    {
        Console.WriteLine("3. Скидки применены");
    }

    protected abstract void SelectDelivery();
    protected abstract void ProcessPayment();
    protected abstract void ArrangeDelivery();
    
    protected virtual void Notify()
    {
        Console.WriteLine("8. Уведомление отправлено");
    }
}