public interface IInventoriable
{
    public int Id { get; }
    public string Name { get; }
    public string DisplayName { get; }
    public ItemType Type { get; }
}
