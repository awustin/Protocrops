using System.Collections.Generic;
using UnityEngine.UIElements;

[UxmlElement]
public partial class BlueprintsSection : VisualElement, INavigatable, IRefreshable
{
    public Blueprint CurrentBlueprint => _currentBlueprint ?? Blueprint.Default;

    private BlueprintsManager _blueprintsManager;
    private InventoryManager _inventoryManager;
    private Label _title;
    private Blueprint _currentBlueprint;
    private readonly Dictionary<string, Blueprint> _cachedBlueprints = new();


    public BlueprintsSection() { }

    public void Init()
    {
        _inventoryManager = InventoryManager.Instance;
        _blueprintsManager = BlueprintsManager.Instance;
        _title = this.Q<Label>("BlueprintTitle");
    }

    public void Refresh()
    {
        SetCurrentBlueprint(_blueprintsManager.Current);
        UpdateBlueprintPartsState();
    }

    public void Navigate(int direction)
    {
        // TODO
    }

    private void SetCurrentBlueprint(GameItemData gameItemData)
    {
        if (gameItemData == null || gameItemData.ModuleBlueprint == null)
        {
            _currentBlueprint?.RemoveFromHierarchy();
            _currentBlueprint = null;
            _title.text = "No blueprints";
            return;
        }

        if (!_cachedBlueprints.TryGetValue(gameItemData.Name, out var blueprint))
        {
            blueprint = new Blueprint(gameItemData);
            _cachedBlueprints.Add(gameItemData.Name, blueprint);
        }

        if (_currentBlueprint != blueprint)
        {
            _currentBlueprint?.RemoveFromHierarchy();
            _currentBlueprint = blueprint;
            Add(_currentBlueprint);
        }

        _title.text = blueprint.Data.DisplayName;
    }

    private void UpdateBlueprintPartsState()
    {
        if (_currentBlueprint == null)
            return;

        var blueprintParts = _currentBlueprint.PartsElements;
        var requiredAmounts = _currentBlueprint.RequiredAmountsMap;

        foreach (var partEl in blueprintParts)
        {
            int currentAmount = _inventoryManager.HowMany(partEl.Data);
    
            partEl.SetState(
                currentAmount >= requiredAmounts[partEl.Data] ? BlueprintPartState.Available : BlueprintPartState.Missing
            );
        }
    }
}
