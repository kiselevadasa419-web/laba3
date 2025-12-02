using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(" СИСТЕМА УВЕДОМЛЕНИЙ О ЗАКАЗАХ ");
        Console.WriteLine("\nВопрос: Есть ли необходимость добавления дополнительных");
        Console.WriteLine("классов или методов для обеспечения безопасности? Почему?\n");
        
        var order = new Order();
        
        order.AddObserver(new ClientNotification());
        order.AddObserver(new ManagerNotification());
        order.AddObserver(new AnalyticsSystem());
        
        Console.WriteLine("Изменение статуса заказа:\n");
        
        order.SetStatus("В обработке");
        order.SetStatus("Проверен");
        order.SetStatus("Отправлен");
        order.SetStatus("Доставлен");
        
        Console.WriteLine("\n ОТВЕТ НА ВОПРОС ");
        Console.WriteLine("\nНет, дополнительные классы или методы для обеспечения");
        Console.WriteLine("безопасности не нужны, потому что:");
        Console.WriteLine("1. Инкапсуляция: Статус заказа меняется только через SetStatus()");
        Console.WriteLine("2. Контроль доступа: Наблюдатели могут только получать уведомления");
        Console.WriteLine("3. Простая логика: Заказ сам отправляет обновления подписчикам");
    }
}