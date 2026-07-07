using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class InventorySection : VisualElement, IRefreshable
{
    private InventoryManager _inventoryManager;
    private ListView _listView;


    public InventorySection() { }

    public void Init()
    {
        _inventoryManager = InventoryManager.Instance;
        _listView = this.Q<ListView>();
    }

    public void Refresh()
    {
        _listView.itemsSource = _inventoryManager.Items;
        _listView.Rebuild();

        if (_inventoryManager.Items.Count > 0 && _listView.selectedIndex < 0)
        {
            _listView.SetSelection(0);
        }
    }

    public GameItem SelectedItem =>
        _listView.selectedIndex >= 0
            ? _inventoryManager.Items[_listView.selectedIndex]
            : GameItem.Default;
}
