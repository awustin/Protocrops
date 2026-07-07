using System.Collections.Generic;

public interface IRequireable<T>
{
    public IReadOnlyList<ItemAmount<T>> Requirements { get; }
}
