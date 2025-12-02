using System;

public class CloseDoorCommand : Command
{
    private readonly Lift _lift;
    private bool _previousDoorState;
    
    public CloseDoorCommand(Lift lift)
    {
        _lift = lift;
    }
    
    public override void Execute()
    {
        _previousDoorState = _lift.AreDoorsOpen();
        _lift.CloseDoors();
    }
    
    public override void Undo()
    {
        if (_previousDoorState)
        {
            _lift.SetDoors(true);
            Console.WriteLine("Отмена: двери открыты");
        }
    }
}