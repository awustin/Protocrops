using UnityEngine;

public class CollectGameItem : MonoBehaviour, IInteractable
{
    private InventoryManager _inventoryManager;
    [SerializeField] private GameItemData _item;

    private void Awake()
    {
        _inventoryManager = InventoryManager.Instance;
    }

    public void Interact(Transform interactor)
    {
        _inventoryManager.Add(_item, Random.Range(1, 4));
    }
}
