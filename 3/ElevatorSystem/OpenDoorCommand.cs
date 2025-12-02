using System;

public class OpenDoorCommand : Command
{
    private readonly Lift _lift;
    private bool _previousDoorState;
    
    public OpenDoorCommand(Lift lift)
    {
        _lift = lift;
    }
    
    public override void Execute()
    {
        _previousDoorState = _lift.AreDoorsOpen();
        _lift.OpenDoors();
    }
    
    public override void Undo()
    {
        if (!_previousDoorState)
        {
            _lift.SetDoors(false);
            Console.WriteLine("Отмена: двери закрыты");
        }
    }
}