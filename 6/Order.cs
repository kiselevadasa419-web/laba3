using System;
using System.Collections.Generic;

public class Order
{
    private IOrderState _currentState;
    private string _orderNumber;
    
    public Order(string orderNumber)
    {
        _orderNumber = orderNumber;
        _currentState = new NewOrderState();
    }
    
    public void SetState(IOrderState state)
    {
        _currentState = state;
    }
    
    public void Process()
    {
        Console.WriteLine($"\nЗаказ №{_orderNumber}");
        Console.WriteLine($"Текущий статус: {_currentState.GetStatus()}");
        _currentState.ProcessOrder(this);
        Console.WriteLine($"Новый статус: {_currentState.GetStatus()}");
    }
    
    public void Cancel()
    {
        if (_currentState.GetStatus() == "Доставлен")
        {
            Console.WriteLine("Невозможно отменить доставленный заказ!");
        }
        else
        {
            Console.WriteLine("Отмена заказа...");
            _currentState = new CancelledOrderState();
            Console.WriteLine($"Статус: {_currentState.GetStatus()}");
        }
    }
    
    public string GetStatus()
    {
        return _currentState.GetStatus();
    }
    
    // Метод для проверки допустимости перехода
    public bool CanChangeTo(string newStatus)
    {
        string current = _currentState.GetStatus();
        
        // Правила переходов
        var allowedTransitions = new Dictionary<string, List<string>>
        {
            { "Новый", new List<string> { "В обработке", "Отменен" } },
            { "В обработке", new List<string> { "Отправлен", "Отменен" } },
            { "Отправлен", new List<string> { "Доставлен" } },
            { "Доставлен", new List<string>() }, // Нельзя менять
            { "Отменен", new List<string>() }    // Нельзя менять
        };
        
        if (allowedTransitions.ContainsKey(current))
        {
            return allowedTransitions[current].Contains(newStatus);
        }
        
        return false;
    }
}