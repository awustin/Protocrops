using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class CargoView : VisualElement
{
    public string CurrentSectionName => _sections[_currentSection].name;
    public bool IsIventorySection => CurrentSectionName == "Inventory";
    public bool IsBlueprintsSection => CurrentSectionName == "Blueprints";
    public bool IsPartsSection => CurrentSectionName == "Parts";
    public InventorySection Inventory => _inventorySection;
    public BlueprintsSection Blueprints => _blueprintsSection;
    public PartsSection Parts => _partsSection;

    private int _currentSection;
    private readonly List<VisualElement> _sections = new();
    private Label _sectionTitle;

    private InventorySection _inventorySection;
    private BlueprintsSection _blueprintsSection;
    private PartsSection _partsSection;


    public CargoView() { }

    public void Init()
    {
        _currentSection = 0;
        _sections.Clear();
        _sectionTitle = this.Q<Label>("Title");

        _inventorySection = this.Q<InventorySection>("Inventory");
        _inventorySection.Init();
        _sections.Add(_inventorySection);

        _blueprintsSection = this.Q<BlueprintsSection>("Blueprints");
        _blueprintsSection.Init();
        _sections.Add(_blueprintsSection);
    
        _partsSection = this.Q<PartsSection>("Parts");
        _partsSection.Init();
        _sections.Add(_partsSection);
    }

    public void SetFirstSection()
    {
        _currentSection = 0;
        Refresh();
    }

    public void Refresh()
    {
        var currenSection = _sections[_currentSection];
        _sectionTitle.text = currenSection.name;

        IRefreshable section = (IRefreshable)currenSection;
        section.Refresh();

        UpdateSectionVisibility();
    }

    public void NavigateRight()
    {
        _currentSection = (_currentSection + 1) % _sections.Count;

        Refresh();
        UpdateSectionVisibility();
    }

    public void NavigateLeft()
    {
        _currentSection = (_currentSection - 1 + _sections.Count) % _sections.Count;

        Refresh();
        UpdateSectionVisibility();
    }

    public GameItem SelectCurrentIndexGameItem()
    {
        return _sections[_currentSection].name == "Inventory"
            ? _inventorySection.SelectedItem
            : GameItem.Default;
    }

    private void UpdateSectionVisibility()
    {
        for (int i = 0; i < _sections.Count; i++)
        {
            _sections[i].style.display =
                i == _currentSection
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
        }
    }
}