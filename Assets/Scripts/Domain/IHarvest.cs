using UnityEngine;

public interface IHarvest
{
    void Collect(IResourceNode node, Transform nodeTransform, IDepot depot, Transform depotTransform);
}