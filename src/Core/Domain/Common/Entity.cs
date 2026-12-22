namespace Umbrella.Domain.Common;

/// <summary>Base type for persisted domain objects.</summary>
public abstract class Entity
{
    public int Id { get; private set; }
}
