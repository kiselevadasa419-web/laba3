using System;
using System.Collections.Generic;

public class ShoppingCartMemento
{
    public List<string> Items { get; }
    
    public ShoppingCartMemento(List<string> items)
    {
        Items = new List<string>(items);
    }
}

public class ShoppingCart
{
    private List<string> _items = new List<string>();
    
    public void AddItem(string item)
    {
        _items.Add(item);
        Console.WriteLine($"Добавлено: {item}");
    }
    
    public void RemoveItem(string item)
    {
        if (_items.Remove(item))
            Console.WriteLine($"Удалено: {item}");
        else
            Console.WriteLine($"Товар '{item}' не найден");
    }
    
    public void DisplayItems()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Корзина пуста");
        }
        else
        {
            Console.WriteLine($"Корзина ({_items.Count} товаров):");
            for (int i = 0; i < _items.Count; i++)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine($"  {i + 1}. {_items[i]}");
            }
        }
    }
    
    public List<string> GetItems() => new List<string>(_items);
    
    public ShoppingCartMemento CreateMemento() => new ShoppingCartMemento(_items);
    
    public void RestoreMemento(ShoppingCartMemento memento) => _items = new List<string>(memento.Items);
}

public class Caretaker
{
    private readonly ShoppingCart _cart;
    private readonly Stack<ShoppingCartMemento> _history = new Stack<ShoppingCartMemento>();
    
    public Caretaker(ShoppingCart cart) => _cart = cart;
    
    public void SaveState()
    {
        _history.Push(_cart.CreateMemento());
        Console.WriteLine("Сохранено");
    }
    
    public void Undo()
    {
        if (_history.Count > 1)
        {
            _history.Pop();
            _cart.RestoreMemento(_history.Peek());
            Console.WriteLine("Отменено");
        }
        else if (_history.Count == 1)
        {
            _cart.RestoreMemento(_history.Peek());
            Console.WriteLine("Возврат к началу");
        }
        else
            Console.WriteLine("Нет сохранений");
    }
    
    public int HistoryCount => _history.Count;
}

class Program
{
    static Dictionary<int, string> catalog = new Dictionary<int, string>()
    {
        {1, "Акварельные краски"},
        {2, "Масляные краски"},
        {3, "Кисти"},
        {4, "Холст 40x50"},
        {5, "Карандаши графитные"}
    };
    
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("=== Паттерн Memento: Корзина покупок ===\n");
        
        Console.WriteLine("Ответы на вопросы:");
        Console.WriteLine("1. Как хранить несколько точек сохранения?");
        Console.WriteLine("   Используется стек (Stack<Memento>) для LIFO.");
        Console.WriteLine("   Каждое сохранение - новый элемент в стеке.");
        Console.WriteLine("   Отмена извлекает предыдущее состояние.\n");
        
        Console.WriteLine("2. Какие ограничения могут возникнуть?");
        Console.WriteLine("   - Потребление памяти (полные копии)");
        Console.WriteLine("   - Производительность при копировании");
        Console.WriteLine("   - Рост стека без ограничений");
        Console.WriteLine("   - Неэффективно для больших объектов\n");
        
        var cart = new ShoppingCart();
        var caretaker = new Caretaker(cart);
        caretaker.SaveState();
        
        while (true)
        {
            Console.WriteLine("\n1. Каталог товаров");
            Console.WriteLine("2. Добавить товар");
            Console.WriteLine("3. Удалить товар");
            Console.WriteLine("4. Показать корзину");
            Console.WriteLine("5. Сохранить состояние");
            Console.WriteLine("6. Отменить действие");
            Console.WriteLine("7. Выход");
            Console.Write("Выбор: ");
            
            string choice = Console.ReadLine();
            Console.WriteLine();
            
            switch (choice)
            {
                case "1":
                    ShowCatalog();
                    break;
                    
                case "2":
                    Console.WriteLine("Выберите товар (1-5):");
                    foreach (var item in catalog)
                        Console.WriteLine($"{item.Key}. {item.Value}");
                    Console.Write("Номер товара: ");
                    
                    if (int.TryParse(Console.ReadLine(), out int itemNum) && catalog.ContainsKey(itemNum))
                        cart.AddItem(catalog[itemNum]);
                    else
                        Console.WriteLine("Некорректный номер товара");
                    break;
                    
                case "3":
                    cart.DisplayItems();
                    if (cart.GetItems().Count > 0)
                    {
                        Console.Write("\nНомер товара для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int removeNum) && removeNum > 0 && removeNum <= cart.GetItems().Count)
                            cart.RemoveItem(cart.GetItems()[removeNum - 1]);
                        else
                            Console.WriteLine("Некорректный номер");
                    }
                    break;
                    
                case "4":
                    cart.DisplayItems();
                    break;
                    
                case "5":
                    caretaker.SaveState();
                    break;
                    
                case "6":
                    caretaker.Undo();
                    Console.WriteLine("Текущая корзина:");
                    cart.DisplayItems();
                    break;
                    
                case "7":
                    Console.WriteLine("Выход...");
                    return;
                    
                default:
                    Console.WriteLine("Неверный выбор (введите 1-7)");
                    break;
            }
        }
    }
    
    static void ShowCatalog()
    {
        Console.WriteLine("Каталог товаров (выбор по номеру):");
        foreach (var item in catalog)
            Console.WriteLine($"{item.Key}. {item.Value}");
    }
}