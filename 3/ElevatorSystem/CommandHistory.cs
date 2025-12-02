using System;
using System.Collections.Generic;

public class CommandHistory
{
    private readonly List<Command> _history = new List<Command>();
    
    public void SaveCommand(Command command)
    {
        _history.Add(command);
    }
    
    public Command GetCommand(int index)
    {
        if (index >= 0 && index < _history.Count)
            return _history[index];
        return null;
    }
    
    public void ClearHistory()
    {
        _history.Clear();
        Console.WriteLine("История команд очищена");
    }
    
    public bool UndoLastCommand()
    {
        if (_history.Count > 0)
        {
            var lastCommand = _history[_history.Count - 1];
            lastCommand.Undo();
            _history.RemoveAt(_history.Count - 1);
            return true;
        }
        return false;
    }
    
    public int GetHistoryCount() => _history.Count;
}