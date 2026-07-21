using System.Collections;
using UnityEngine;

public class Harvester : Unid, IHarvest
{
    [SerializeField] private int loadPerTrip = 10;
    private int currentLoad;
    private ResourceType loadedResourceType;

    public void Collect(IResourceNode node, Transform nodeTransform,
                        IDepot depot, Transform depotTransform)
    {
        StopAllCoroutines();
        StartCoroutine(HarvestCycle(node, nodeTransform, depot, depotTransform));
    }

    private IEnumerator HarvestCycle(IResourceNode node, Transform nodeTransform,
                                     IDepot depot, Transform depotTransform)
    {
        Debug.Log(node.IsDepleted);
        while (!node.IsDepleted)
        {

            // 1. Move to node
            MoveTo(nodeTransform.position);
            yield return new WaitUntil(() => HasArrived);

            // 2. Extract
            int extracted = node.Extract(loadPerTrip);
            if (extracted == 0) yield break;
            currentLoad = extracted;
            loadedResourceType = node.Type;

            // 3. Move to depot
            MoveTo(depotTransform.position);
            yield return new WaitUntil(() => HasArrived);

            // 4. Deposit
            depot.Deposit(loadedResourceType, currentLoad);
            currentLoad = 0;
        }
    }
}