public interface IResourceNode
{
    ResourceType Type { get; }
    bool IsDepleted { get; }
    int Extract(int amount);
}