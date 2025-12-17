using System;

class Program
{
    static void Main()
    {
        string[] products = { 
            "Акварельные краски - 1500 руб.", 
            "Холст 50x70 - 2500 руб.", 
            "Кисти набор - 800 руб." 
        };
        
        Console.WriteLine("=== ИНТЕРНЕТ-МАГАЗИН АРТ МАТЕРИАЛОВ ===\n");
        
        Console.WriteLine("Выберите товар (1-3):");
        for (int i = 0; i < products.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {products[i]}");
        }
        
        Console.Write("\nВаш выбор: ");
        string choice = Console.ReadLine();
        
        string[] selected = choice switch
        {
            "1" => new[] { products[0] },
            "2" => new[] { products[1] },
            "3" => new[] { products[2] },
            _ => new[] { products[0] }
        };
        
        Console.WriteLine("\nТип доставки:");
        Console.WriteLine("1. Стандартная (3-5 дней)");
        Console.WriteLine("2. Экспресс (1-2 дня)");
        Console.Write("Ваш выбор: ");
        
        string typeChoice = Console.ReadLine();
        OrderProcessing order;
        
        if (typeChoice == "2")
        {
            order = new ExpressOrderProcessing();
        }
        else
        {
            order = new StandardOrderProcessing();
        }
        
        order.ProcessOrder(selected);
        
        Console.WriteLine("\n ОТВЕТ НА ВОПРОС ");
        Console.WriteLine("Как добавить заказ с предоплатой:");
        Console.WriteLine("1. Создать класс PrepaidOrderProcessing");
        Console.WriteLine("2. Унаследовать от OrderProcessing");
        Console.WriteLine("3. В методе ProcessPayment() добавить проверку предоплаты");
        Console.WriteLine("4. В методе ArrangeDelivery() добавить логику 'доставка после оплаты'");
        Console.WriteLine("5. Добавить в выбор типа заказа в Program.cs");
    }
}