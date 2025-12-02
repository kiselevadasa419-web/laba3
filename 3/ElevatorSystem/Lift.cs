using System;
using System.Collections.Generic;

public class Lift
{
    private int _currentFloor;
    private bool _doorsOpen;
    private int _peopleCount;
    private readonly int _maxCapacity = 6;
    private readonly int _maxFloor = 3;
    private readonly int _minFloor = 1;
    
    public Lift()
    {
        _currentFloor = 1;
        _doorsOpen = false;
        _peopleCount = 0;
    }
    
    public void MoveUp()
    {
        if (_doorsOpen)
        {
            Console.WriteLine("Нельзя двигаться с открытыми дверями!");
            return;
        }
        
        if (_currentFloor < _maxFloor)
        {
            _currentFloor++;
            Console.WriteLine($"Лифт поднимается на этаж {_currentFloor}");
        }
        else
        {
            Console.WriteLine("Достигнут максимальный этаж!");
        }
    }
    
    public void MoveDown()
    {
        if (_doorsOpen)
        {
            Console.WriteLine("Нельзя двигаться с открытыми дверями!");
            return;
        }
        
        if (_currentFloor > _minFloor)
        {
            _currentFloor--;
            Console.WriteLine($"Лифт опускается на этаж {_currentFloor}");
        }
        else
        {
            Console.WriteLine("Достигнут минимальный этаж!");
        }
    }
    
    public void OpenDoors()
    {
        _doorsOpen = true;
        Console.WriteLine($"Двери открыты на этаже {_currentFloor}");
    }
    
    public void CloseDoors()
    {
        _doorsOpen = false;
        Console.WriteLine("Двери закрыты");
    }
    
    public void PeopleEnter(int count)
    {
        if (!_doorsOpen)
        {
            Console.WriteLine("Двери закрыты! Невозможно войти");
            return;
        }
        
        if (_peopleCount + count <= _maxCapacity)
        {
            _peopleCount += count;
            Console.WriteLine($"Вошли {count} человек. Всего в лифте: {_peopleCount}");
        }
        else
        {
            Console.WriteLine($"Перегруз! Максимум {_maxCapacity} человек. Текущее количество: {_peopleCount}");
        }
    }
    
    public void PeopleExit(int count)
    {
        if (!_doorsOpen)
        {
            Console.WriteLine("Двери закрыты! Невозможно выйти");
            return;
        }
        
        if (_peopleCount >= count)
        {
            _peopleCount -= count;
            Console.WriteLine($"Вышли {count} человек. Всего в лифте: {_peopleCount}");
        }
        else
        {
            Console.WriteLine($"Нельзя выйти больше людей чем есть в лифте! Текущее количество: {_peopleCount}");
        }
    }
    
    public void DisplayStatus()
    {
        Console.WriteLine($"\n=== Статус лифта ===");
        Console.WriteLine($"Этаж: {_currentFloor}");
        Console.WriteLine($"Двери: {(_doorsOpen ? "Открыты" : "Закрыты")}");
        Console.WriteLine($"Людей в лифте: {_peopleCount}/{_maxCapacity}");
        Console.WriteLine("===================\n");
    }
    
    // Методы для отмены команд
    public int GetCurrentFloor() => _currentFloor;
    public bool AreDoorsOpen() => _doorsOpen;
    public int GetPeopleCount() => _peopleCount;
    
    public void SetFloor(int floor) => _currentFloor = floor;
    public void SetDoors(bool open) => _doorsOpen = open;
    public void SetPeopleCount(int count) => _peopleCount = count;
}