using System;

public class LiftControl
{
    private readonly Lift _lift;
    private readonly CommandHistory _history;
    
    public LiftControl(Lift lift)
    {
        _lift = lift;
        _history = new CommandHistory();
    }
    
    public void ExecuteCommand(Command command)
    {
        command.Execute();
        _history.SaveCommand(command);
    }
    
    public void UndoLastCommand()
    {
        if (!_history.UndoLastCommand())
        {
            Console.WriteLine("Нет команд для отмены");
        }
    }
}