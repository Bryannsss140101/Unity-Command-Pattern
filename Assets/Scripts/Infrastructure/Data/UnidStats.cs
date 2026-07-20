using UnityEngine;

[CreateAssetMenu(fileName = "UnidadStats", menuName = "RTS/UnidadStats")]
public class UnidStats : ScriptableObject
{
    public int health = 100;
    public float speed = 4f;
    public float angularSpeed = 360f;
    public float acceleration = 12f;
}