using UnityEngine.UIElements;

[UxmlElement]
public partial class PartsSection : VisualElement, IRefreshable
{
    public GameItemData SelectedPart => SelectAffordableOrDefault();

    private PartsManager _partsManager;
    private ListView _catalogListView;

    public PartsSection() { }

    public void Init()
    {
        _partsManager = PartsManager.Instance;
        _catalogListView = this.Q<ListView>();

        _catalogListView.makeItem = MakeItem;
        _catalogListView.bindItem = BindItem;
        _catalogListView.itemsSource = _partsManager.Catalog;
    }

    public void Refresh()
    {
        _partsManager.RefreshCatalog();
        // If list reference change to new instance, uncomment
        // _catalogListView.itemsSource = _partsManager.Catalog;

        // Valid no layout changes are needed. Else use Build()
        _catalogListView.RefreshItems();

        if (_partsManager.Catalog.Count > 0 && _catalogListView.selectedIndex < 0)
        {
            _catalogListView.SetSelection(0);
        }
    }

    public GameItemData SelectAffordablePartData()
    {
        if (_catalogListView.selectedIndex < 0)
            return GameItemData.Default;

        var data = _partsManager.Catalog[_catalogListView.selectedIndex];

        if (!data.IsAffordable)
            return GameItemData.Default;

        return data.Item;
    }

    private VisualElement MakeItem()
    {
        return new Label();
    }

    private void BindItem(VisualElement element, int index)
    {
        var part = _partsManager.Catalog[index];

        var label = (Label)element;
        label.text = part.Item.DisplayName;

        element.EnableInClassList("part--not-affordable", !part.IsAffordable);
        element.SetEnabled(part.IsAffordable);
    }

    private GameItemData SelectAffordableOrDefault()
    {
        if (_catalogListView.selectedIndex < 0)
            return GameItemData.Default;

        var catalogPart = _partsManager.Catalog[_catalogListView.selectedIndex];

        return catalogPart.IsAffordable ? catalogPart.Item : GameItemData.Default;
    }
}
