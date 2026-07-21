using UnityEngine;

public class HarvestCommand : ICommand<IHarvest>
{
    private readonly IResourceNode node;
    private readonly Transform nodeTransform;
    private readonly IDepot depot;
    private readonly Transform depotTransform;

    public HarvestCommand(IResourceNode node, Transform nodeTransform, IDepot depot, Transform depotTransform)
    {
        this.node = node;
        this.nodeTransform = nodeTransform;
        this.depot = depot;
        this.depotTransform = depotTransform;
    }

    public void Execute(IHarvest actor) =>
        actor.Collect(node, nodeTransform, depot, depotTransform);
}