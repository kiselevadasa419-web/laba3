using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" КАТАЛОГ ИНТЕРНЕТ-МАГАЗИНА АРТ МАТЕРИАЛОВ \n");
        
        var catalog = new Catalog();
        
        catalog.AddProduct(new Product("Акварельные краски", "Краски", 1500, 5));
        catalog.AddProduct(new Product("Масляные краски", "Краски", 2500, 4));
        catalog.AddProduct(new Product("Гуашь", "Краски", 800, 3));
        catalog.AddProduct(new Product("Холст 50x70", "Холсты", 2000, 3));
        catalog.AddProduct(new Product("Холст 40x60", "Холсты", 1500, 4));
        catalog.AddProduct(new Product("Кисти набор", "Кисти", 800, 5));
        catalog.AddProduct(new Product("Мольберт", "Аксессуары", 3000, 2));
        catalog.AddProduct(new Product("Палитра", "Аксессуары", 500, 3));
        
        bool exit = false;
        
        while (!exit)
        {
            Console.WriteLine("\nВыберите способ обхода каталога:");
            Console.WriteLine("1. По категориям");
            Console.WriteLine("2. По цене (сначала дешевые)");
            Console.WriteLine("3. По цене (сначала дорогие)");
            Console.WriteLine("4. По популярности (сначала популярные)");
            Console.WriteLine("5. Выйти");
            Console.Write("\nВаш выбор: ");
            
            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    Console.WriteLine("\nВыберите категорию:");
                    Console.WriteLine("1. Краски");
                    Console.WriteLine("2. Холсты");
                    Console.WriteLine("3. Кисти");
                    Console.WriteLine("4. Аксессуары");
                    Console.Write("Ваш выбор: ");
                    
                    string catChoice = Console.ReadLine();
                    string category = catChoice switch
                    {
                        "1" => "Краски",
                        "2" => "Холсты",
                        "3" => "Кисти",
                        "4" => "Аксессуары",
                        _ => "Краски"
                    };
                    
                    catalog.DisplayByCategory(category);
                    break;
                    
                case "2":
                    catalog.DisplayByPrice(true);
                    break;
                    
                case "3":
                    catalog.DisplayByPrice(false);
                    break;
                    
                case "4":
                    catalog.DisplayByPopularity(false);
                    break;
                    
                case "5":
                    exit = true;
                    Console.WriteLine("Выход из программы");
                    break;
                    
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
            
            if (choice != "5" && !exit)
            {
                Console.Write("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
                Console.WriteLine(" КАТАЛОГ ИНТЕРНЕТ-МАГАЗИНА АРТ МАТЕРИАЛОВ \n");
            }
        }
        
        Console.WriteLine("\n ОТВЕТ НА ВОПРОС ");
        Console.WriteLine("\nЕсли нет товаров по критерию:");
        Console.WriteLine("1. В CategoryIterator.HasNext() проверять наличие товаров");
        Console.WriteLine("2. В Catalog.DisplayByCategory() выводить сообщение");
        Console.WriteLine("3. Можно добавить метод GetAvailableCategories()");
        Console.WriteLine("4. Либо фильтровать товары перед созданием итератора");
    }
}