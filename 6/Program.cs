using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ СОСТОЯНИЕМ ЗАКАЗА ===\n");
        
        // Создаем заказ
        var order = new Order("ART-2024-001");
        
        bool exit = false;
        
        while (!exit)
        {
            Console.WriteLine($"\nЗаказ №ART-2025-001");
            Console.WriteLine($"Текущий статус: {order.GetStatus()}\n");
            
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Обработать заказ (перейти к следующему статусу)");
            Console.WriteLine("2. Отменить заказ");
            Console.WriteLine("3. Проверить возможные переходы");
            Console.WriteLine("4. Выйти");
            Console.Write("\nВаш выбор: ");
            
            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    Console.WriteLine();
                    order.Process();
                    break;
                    
                case "2":
                    Console.WriteLine();
                    order.Cancel();
                    break;
                    
                case "3":
                    Console.WriteLine("\nВозможные переходы:");
                    string[] allStatuses = { "Новый", "В обработке", "Отправлен", "Доставлен", "Отменен" };
                    foreach (var status in allStatuses)
                    {
                        if (order.CanChangeTo(status))
                        {
                            Console.WriteLine($"Можно перейти в: {status}");
                        }
                    }
                    break;
                    
                case "4":
                    exit = true;
                    Console.WriteLine("\nВыход из программы");
                    break;
                    
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
            
            if (!exit)
            {
                Console.Write("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ СОСТОЯНИЕМ ЗАКАЗА ===\n");
            }
        }
        
        Console.WriteLine("\n=== ОТВЕТ НА ВОПРОС ===");
        Console.WriteLine("\nКак обеспечить корректность переходов:");
        Console.WriteLine("1. Метод CanChangeTo() проверяет допустимость перехода");
        Console.WriteLine("2. В каждом состоянии свой ProcessOrder() с ограничениями");
        Console.WriteLine("3. В Cancel() проверка на 'Доставлен'");
        Console.WriteLine("4. В DeliveredOrderState.ProcessOrder() запрет изменений");
        Console.WriteLine("5. В CancelledOrderState.ProcessOrder() запрет изменений");
    }
}