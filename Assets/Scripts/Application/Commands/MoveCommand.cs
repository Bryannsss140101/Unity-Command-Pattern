using UnityEngine;

public class MoveCommand : ICommand<IMovable>
{
    private readonly Vector3 destination;

    public MoveCommand(Vector3 destination) =>
        this.destination = destination;

    public void Execute(IMovable actor) =>
        actor.MoveTo(destination);
}