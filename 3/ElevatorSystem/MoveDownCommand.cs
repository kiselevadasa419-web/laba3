using System;

public class MoveDownCommand : Command
{
    private readonly Lift _lift;
    private int _previousFloor;
    
    public MoveDownCommand(Lift lift)
    {
        _lift = lift;
    }
    
    public override void Execute()
    {
        _previousFloor = _lift.GetCurrentFloor();
        _lift.MoveDown();
    }
    
    public override void Undo()
    {
        if (_previousFloor != 0)
        {
            _lift.SetFloor(_previousFloor);
            Console.WriteLine($"Отмена: вернулись на этаж {_previousFloor}");
        }
    }
}