using UnityEngine;

public interface IMovable
{
    bool HasArrived { get; }
    void MoveTo(Vector3 destination);
}