using System;
using System.Collections.Generic;

public abstract class Command
{
    public abstract void Execute();
    public abstract void Undo();
}

public class MoveUpCommand : Command
{
    private readonly LiftControl _lift;
    
    public MoveUpCommand(LiftControl lift)
    {
        _lift = lift;
    }
    
    public override void Execute()
    {
        _lift.MoveUp();
    }
    
    public override void Undo()
    {
        _lift.MoveDown();
    }
}

public class MoveDownCommand : Command
{
    private readonly LiftControl _lift;
    
    public MoveDownCommand(LiftControl lift)
    {
        _lift = lift;
    }
    
    public override void Execute()
    {
        _lift.MoveDown();
    }
    
    public override void Undo()
    {
        _lift.MoveUp();
    }
}

public class OpenDoorCommand : Command
{
    private readonly LiftControl _lift;
    
    public OpenDoorCommand(LiftControl lift)
    {
        _lift = lift;
    }
    
    public override void Execute()
    {
        _lift.OpenDoor();
    }
    
    public override void Undo()
    {
        _lift.CloseDoor();
    }
}

public class CloseDoorCommand : Command
{
    private readonly LiftControl _lift;
    
    public CloseDoorCommand(LiftControl lift)
    {
        _lift = lift;
    }
    
    public override void Execute()
    {
        _lift.CloseDoor();
    }
    
    public override void Undo()
    {
        _lift.OpenDoor();
    }
}

public class CommandHistory
{
    private readonly Stack<Command> _history = new Stack<Command>();
    
    public void Push(Command command)
    {
        _history.Push(command);
    }
    
    public Command Pop()
    {
        if (_history.Count > 0)
        {
            return _history.Pop();
        }
        return null;
    }
    
    public bool CanUndo()
    {
        return _history.Count > 0;
    }
    
    public int GetHistoryCount()
    {
        return _history.Count;
    }
    
    public IEnumerable<Command> GetAllCommands()
    {
        return _history.ToArray();
    }
}

public class LiftControl
{
    private int _currentFloor = 1;
    private bool _doorOpen = false;
    private readonly CommandHistory _history = new CommandHistory();
    
    public void MoveUp()
    {
        _currentFloor++;
        Console.WriteLine($"Лифт поднялся на этаж {_currentFloor}");
    }
    
    public void MoveDown()
    {
        if (_currentFloor > 1)
        {
            _currentFloor--;
            Console.WriteLine($"Лифт опустился на этаж {_currentFloor}");
        }
        else
        {
            Console.WriteLine("Лифт уже на первом этаже");
        }
    }
    
    public void OpenDoor()
    {
        if (_doorOpen)
        {
            Console.WriteLine("Дверь уже открыта");
            return;
        }
        _doorOpen = true;
        Console.WriteLine("Дверь лифта открыта");
    }
    
    public void CloseDoor()
    {
        if (!_doorOpen)
        {
            Console.WriteLine("Дверь уже закрыта");
            return;
        }
        _doorOpen = false;
        Console.WriteLine("Дверь лифта закрыта");
    }
    
    public void ExecuteCommand(Command command)
    {
        command.Execute();
        _history.Push(command);
        Console.WriteLine("Команда выполнена и добавлена в историю");
    }
    
    public void UndoLastCommand()
    {
        if (_history.CanUndo())
        {
            Command lastCommand = _history.Pop();
            lastCommand.Undo();
            Console.WriteLine("Последняя команда отменена");
        }
        else
        {
            Console.WriteLine("Нет команд для отмены");
        }
    }
    
    public void ShowHistory()
    {
        Console.WriteLine("\nИстория команд");
        int index = 1;
        foreach (var cmd in _history.GetAllCommands())
        {
            Console.WriteLine($"{index}. {cmd.GetType().Name}");
            index++;
        }
    }
    
    public int GetCurrentFloor()
    {
        return _currentFloor;
    }
    
    public bool IsDoorOpen()
    {
        return _doorOpen;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Система управления лифтом\n");
        
        LiftControl lift = new LiftControl();
        
        Console.WriteLine("Вопрос: Как вы реализуете отмену нескольких последних команд? Какие ограничения могут возникнуть в вашей системе?");
        Console.WriteLine("Ответ: Реализую через CommandHistory с использованием стека (Stack<Command>).");
        Console.WriteLine("1. Каждая команда помещается в стек при выполнении");
        Console.WriteLine("2. Для отмены извлекается из стека и вызывается Undo()");
        Console.WriteLine("3. Для отмены нескольких команд можно вызвать Undo() несколько раз");
        Console.WriteLine("\nОграничения системы:");
        Console.WriteLine("1. Память: история команд занимает память");
        Console.WriteLine("2. Невозможно отменить отдельные действия в середине истории");
        Console.WriteLine("3. Некоторые команды могут быть необратимы (например, если лифт сломался)");
        Console.WriteLine("4. Ограничение по глубине истории\n");
        
        bool running = true;
        
        while (running)
        {
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1. Подняться на этаж вверх");
            Console.WriteLine("2. Опуститься на этаж вниз");
            Console.WriteLine("3. Открыть дверь");
            Console.WriteLine("4. Закрыть дверь");
            Console.WriteLine("5. Отменить последнюю команду");
            Console.WriteLine("6. Показать историю команд");
            Console.WriteLine("7. Выход");
            Console.Write("> ");
            
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        lift.ExecuteCommand(new MoveUpCommand(lift));
                        break;
                    case 2:
                        lift.ExecuteCommand(new MoveDownCommand(lift));
                        break;
                    case 3:
                        lift.ExecuteCommand(new OpenDoorCommand(lift));
                        break;
                    case 4:
                        lift.ExecuteCommand(new CloseDoorCommand(lift));
                        break;
                    case 5:
                        lift.UndoLastCommand();
                        break;
                    case 6:
                        lift.ShowHistory();
                        break;
                    case 7:
                        running = false;
                        Console.WriteLine("Выход из системы...");
                        break;
                    default:
                        Console.WriteLine("Некорректный выбор");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Некорректный ввод");
            }
        }
    }
}