using System.Collections.Generic;
using System.Linq;

public class InventoryManager : Singleton<InventoryManager>
{
    public List<GameItem> Items => _inventory.ItemsList;

    private Inventory _inventory;

    private void Awake()
    {
        _inventory = new();
    }

    public void Add(GameItemData itemData, int amount) => AddItemToInventory(this, (itemData, amount));

    public bool Consume(GameItem gameItem, int amount)
    {
        if (_inventory.GetItemAmount(gameItem.Data) < amount)
            return false;

        _inventory.AddItem(gameItem.Data, -amount);
        return true;
    }

    public bool Consume(IReadOnlyList<ItemAmount<GameItemData>> itemRequirements)
    {
        if (!CanCraft(itemRequirements))
            return false;

        foreach (var requirement in itemRequirements)
        {
            _inventory.AddItem(requirement.Item, -requirement.Amount);
        }

        return true;
    }

    public int HowMany(GameItemData lookupItemData) => _inventory.GetItemAmount(lookupItemData);

    public bool CanCraft(IReadOnlyList<ItemAmount<GameItemData>> partRequirements)
    {
        foreach (var requirement in partRequirements)
        {
            if (_inventory.GetItemAmount(requirement.Item) < requirement.Amount)
                return false;
        }

        return true;
    }

    private void AddItemToInventory(object sender, object e)
    {
        var (item, quantity) = ((GameItemData, int))e;

        _inventory.AddItem(item, quantity);
    }
}