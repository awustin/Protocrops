using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class CatalogPart
{
    public GameItemData Item;
    public bool IsAffordable;

    public override string ToString() => Item.DisplayName;
}

public class PartsManager : Singleton<PartsManager>
{
    public List<CatalogPart> Catalog => _catalog;

    private EventManager _eventManager;
    private InventoryManager _inventoryManager;
    [SerializeField] private List<CatalogPart> _catalog;

    private void Awake()
    {
        _eventManager = EventManager.Instance;
        _inventoryManager = InventoryManager.Instance;
    }

    public void RefreshCatalog()
    {
        for (int i = 0; i < _catalog.Count; i++)
        {
            var catalogPart = _catalog[i];
            catalogPart.IsAffordable = _inventoryManager.CanCraft(
                catalogPart.Item.Requirements
            );
        }
    }
}