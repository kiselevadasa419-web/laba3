using System;

public class PeopleEnterCommand : Command
{
    private readonly Lift _lift;
    private readonly int _count;
    private int _previousPeopleCount;
    
    public PeopleEnterCommand(Lift lift, int count)
    {
        _lift = lift;
        _count = count;
    }
    
    public override void Execute()
    {
        _previousPeopleCount = _lift.GetPeopleCount();
        _lift.PeopleEnter(_count);
    }
    
    public override void Undo()
    {
        _lift.SetPeopleCount(_previousPeopleCount);
        Console.WriteLine($"Отмена: вышли {_count} человек");
    }
}