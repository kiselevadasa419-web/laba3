using System;
using System.Collections.Generic;
using System.Text.Json;

public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    
    public Product(string name, decimal price)
    {
        Name = name ?? "Без названия";
        Price = price;
    }
    
    public override string ToString() => $"{Name} - {Price:C}";
}

public class CartMemento
{
    public string State { get; }
    
    public CartMemento(string state)
    {
        State = state;
    }
}

public class ShoppingCart
{
    private List<Product> _items = new List<Product>();
    
    public void AddProduct(string name, decimal price)
    {
        _items.Add(new Product(name, price));
        Console.WriteLine($"Добавлено: {name} - {price:C}");
    }
    
    public void RemoveProduct(string productName)
    {
        var product = _items.Find(p => p.Name == productName);
        if (product != null)
        {
            _items.Remove(product);
            Console.WriteLine($"Удалено: {product}");
        }
        else
        {
            Console.WriteLine($"Товар '{productName}' не найден");
        }
    }
    
    public void DisplayCart()
    {
        Console.WriteLine("\n=== ТЕКУЩАЯ КОРЗИНА ===");
        if (_items.Count == 0)
        {
            Console.WriteLine("Корзина пуста");
        }
        else
        {
            decimal total = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_items[i]}");
                total += _items[i].Price;
            }
            Console.WriteLine($"ИТОГО: {total:C}");
        }
        Console.WriteLine("=====================\n");
    }
    
    public CartMemento Save()
    {
        var state = JsonSerializer.Serialize(_items);
        return new CartMemento(state);
    }
    
    public void Restore(CartMemento memento)
    {
        try
        {
            var items = JsonSerializer.Deserialize<List<Product>>(memento.State);
            if (items != null)
            {
                _items = items;
            }
        }
        catch
        {
            Console.WriteLine("Ошибка восстановления!");
        }
    }
}

public class CartHistory
{
    private Stack<CartMemento> _undoStack = new Stack<CartMemento>();
    private Stack<CartMemento> _redoStack = new Stack<CartMemento>();
    
    public void Save(ShoppingCart cart)
    {
        _undoStack.Push(cart.Save());
        _redoStack.Clear();
        Console.WriteLine("Состояние сохранено");
    }
    
    public bool Undo(ShoppingCart cart)
    {
        if (_undoStack.Count > 1)
        {
            _redoStack.Push(_undoStack.Pop());
            cart.Restore(_undoStack.Peek());
            Console.WriteLine("Undo выполнен");
            return true;
        }
        Console.WriteLine("Нечего отменять");
        return false;
    }
    
    public bool Redo(ShoppingCart cart)
    {
        if (_redoStack.Count > 0)
        {
            var state = _redoStack.Pop();
            _undoStack.Push(state);
            cart.Restore(state);
            Console.WriteLine("Redo выполнен");
            return true;
        }
        Console.WriteLine("Нечего повторять");
        return false;
    }
    
    public void ClearHistory()
    {
        _undoStack.Clear();
        _redoStack.Clear();
        Console.WriteLine("История очищена");
    }
    
    public void ShowHistory()
    {
        Console.WriteLine("\n=== ИСТОРИЯ ===");
        Console.WriteLine($"Undo доступно: {Math.Max(0, _undoStack.Count - 1)} действий");
        Console.WriteLine($"Redo доступно: {_redoStack.Count} действий");
        Console.WriteLine("==============\n");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== КОРЗИНА ПОКУПОК ===");
        
        var cart = new ShoppingCart();
        var history = new CartHistory();
        
        // Начальное состояние
        history.Save(cart);
        
        bool exit = false;
        
        while (!exit)
        {
            cart.DisplayCart();
            
            Console.WriteLine("1. Добавить товар");
            Console.WriteLine("2. Удалить товар");
            Console.WriteLine("3. Сохранить состояние");
            Console.WriteLine("4. Отменить (Undo)");
            Console.WriteLine("5. Повторить (Redo)");
            Console.WriteLine("6. Показать историю");
            Console.WriteLine("7. Очистить историю");
            Console.WriteLine("8. Выйти");
            Console.Write("\nВыбор: ");
            
            string? choice = Console.ReadLine();
            Console.WriteLine();
            
            switch (choice)
            {
                case "1":
                    Console.Write("Название: ");
                    string? name = Console.ReadLine();
                    Console.Write("Цена: ");
                    string? priceInput = Console.ReadLine();
                    if (decimal.TryParse(priceInput, out decimal price))
                    {
                        if (!string.IsNullOrEmpty(name))
                        {
                            cart.AddProduct(name, price);
                            history.Save(cart);
                        }
                        else
                        {
                            Console.WriteLine("Название не может быть пустым");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Некорректная цена");
                    }
                    break;
                    
                case "2":
                    Console.Write("Название для удаления: ");
                    string? removeName = Console.ReadLine();
                    if (!string.IsNullOrEmpty(removeName))
                    {
                        cart.RemoveProduct(removeName);
                        history.Save(cart);
                    }
                    else
                    {
                        Console.WriteLine("Название не может быть пустым");
                    }
                    break;
                    
                case "3":
                    history.Save(cart);
                    break;
                    
                case "4":
                    history.Undo(cart);
                    break;
                    
                case "5":
                    history.Redo(cart);
                    break;
                    
                case "6":
                    history.ShowHistory();
                    break;
                    
                case "7":
                    history.ClearHistory();
                    // Сохраняем текущее состояние как начальное
                    history.Save(cart);
                    break;
                    
                case "8":
                    exit = true;
                    Console.WriteLine("Выход");
                    break;
                    
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
            
            if (!exit)
            {
                Console.WriteLine("\nНажмите Enter...");
                Console.ReadLine();
                Console.Clear();
                Console.WriteLine("=== КОРЗИНА ПОКУПОК ===");
            }
        }
        
        Console.WriteLine("\n=== Ответ на вопрос ===");
        Console.WriteLine("Для хранения нескольких точек сохранения используем два стека:");
        Console.WriteLine("- UndoStack: хранит историю изменений");
        Console.WriteLine("- RedoStack: хранит отмененные действия для возможности повтора");
        Console.WriteLine("При новом действии RedoStack очищается.");
        Console.WriteLine("Ограничения: большой расход памяти при многих сохранениях.");
    }
}