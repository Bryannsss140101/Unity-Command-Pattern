using UnityEngine;

public class ResourceNode : MonoBehaviour, IResourceNode
{
    [SerializeField] private ResourceType type;
    [SerializeField] private int remainingAmount = 100;

    public ResourceType Type => type;
    public bool IsDepleted => remainingAmount <= 0;

    public int Extract(int amount)
    {
        var extracted = Mathf.Min(amount, remainingAmount);
        
        remainingAmount -= extracted;
        
        return extracted;
    }
}