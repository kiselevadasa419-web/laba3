using System;

public class PeopleExitCommand : Command
{
    private readonly Lift _lift;
    private readonly int _count;
    private int _previousPeopleCount;
    
    public PeopleExitCommand(Lift lift, int count)
    {
        _lift = lift;
        _count = count;
    }
    
    public override void Execute()
    {
        _previousPeopleCount = _lift.GetPeopleCount();
        _lift.PeopleExit(_count);
    }
    
    public override void Undo()
    {
        _lift.SetPeopleCount(_previousPeopleCount);
        Console.WriteLine($"Отмена: вошли {_count} человек");
    }
}