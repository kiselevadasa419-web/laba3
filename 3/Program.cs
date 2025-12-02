using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(" СИСТЕМА УПРАВЛЕНИЯ ЛИФТОМ \n");
        
        var lift = new Lift();
        var controller = new LiftControl(lift);
        
        // Пример работы лифта
        Console.WriteLine("Демонстрация работы лифта:\n");
        
        // 1. Открываем двери
        controller.ExecuteCommand(new OpenDoorCommand(lift));
        
        // 2. Люди входят
        controller.ExecuteCommand(new PeopleEnterCommand(lift, 3));
        
        // 3. Закрываем двери
        controller.ExecuteCommand(new CloseDoorCommand(lift));
        
        // 4. Поднимаемся на 2 этаж
        controller.ExecuteCommand(new MoveUpCommand(lift));
        
        // 5. Поднимаемся на 3 этаж
        controller.ExecuteCommand(new MoveUpCommand(lift));
        
        // 6. Открываем двери
        controller.ExecuteCommand(new OpenDoorCommand(lift));
        
        // 7. Люди выходят
        controller.ExecuteCommand(new PeopleExitCommand(lift, 2));
        
        // 8. Отменяем последнюю команду (люди выходят)
        Console.WriteLine("\n Отмена последней команды ");
        controller.UndoLastCommand();
        
        // 9. Открываем двери
        controller.ExecuteCommand(new OpenDoorCommand(lift));
        
        // 10. Люди выходят
        controller.ExecuteCommand(new PeopleExitCommand(lift, 2));
        
        Console.WriteLine("\n=== ОТВЕТ НА ВОПРОС ===");
        Console.WriteLine("\nКак реализовать отмену нескольких последних команд?");
        Console.WriteLine("Добавить в CommandHistory метод UndoMultipleCommands(int count),");
        Console.WriteLine("который будет вызывать UndoLastCommand() count раз.");
        
        Console.WriteLine("\nКакие ограничения могут возникнуть?");
        Console.WriteLine("1. Память для хранения истории команд");
        Console.WriteLine("2. Не все команды можно корректно отменить");
        Console.WriteLine("3. Зависимости между командами");
    }
}