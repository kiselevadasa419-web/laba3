class Program
{
    static void Main(string[] args)
    {
        // Сумма заказа
        decimal total = 3500;
        Console.WriteLine($"Заказ на сумму: {total} руб.\n");
        
        // Создаем заказ
        var order = new Order();
        
        // Меню выбора оплаты
        Console.WriteLine("Выберите способ оплаты:");
        Console.WriteLine("1 - Карта");
        Console.WriteLine("2 - PayPal");
        Console.WriteLine("3 - При получении");
        Console.WriteLine("4 - Сбербанк Онлайн");
        Console.Write("\nВаш выбор: ");
        
        string choice = Console.ReadLine();
        
        // Устанавливаем стратегию оплаты
        switch (choice)
        {
            case "1":
                order.SetPayment(new CreditCardPayment());
                break;
            case "2":
                order.SetPayment(new PayPalPayment());
                break;
            case "3":
                order.SetPayment(new CashOnDeliveryPayment());
                break;
            case "4":
                order.SetPayment(new SberbankOnlinePayment());
                break;
            default:
                Console.WriteLine("Неверный выбор");
                return;
        }
        
        // Обрабатываем заказ
        Console.WriteLine("\nОбработка платежа:");
        order.ProcessOrder(total);
        
        Console.WriteLine("\n--- Инструкция по добавлению новой оплаты ---");
        Console.WriteLine("1. Создать класс, например: CryptoPayment");
        Console.WriteLine("2. Унаследовать от PaymentStrategy");
        Console.WriteLine("3. Реализовать метод Pay()");
        Console.WriteLine("4. Добавить выбор в меню Program.cs");
    }
}