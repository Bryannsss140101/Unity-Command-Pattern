using System.Collections.Generic;
using UnityEngine;

public class Depot : MonoBehaviour, IDepot
{
    private readonly Dictionary<ResourceType, int> stock = new()
    {
        { ResourceType.Wood, 0 },
        { ResourceType.Gold, 0 }
    };

    public void Deposit(ResourceType type, int amount)
    {
        stock[type] += amount;
        Debug.Log($"{type}: {stock[type]}");
    }
}