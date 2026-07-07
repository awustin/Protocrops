using UnityEngine;
using UnityEngine.UIElements;

public class CargoScreenManager : Singleton<CargoScreenManager>
{
    private InventoryManager _inventoryManager;
    private EventManager _eventManager;
    private GameModeManager _gameModeManager;
    [SerializeField] private PanelRenderer _panel;
    private CargoView _cargoView;
    private VisualElement _root;
    private bool _visible;

    private void Awake()
    {
        _inventoryManager = InventoryManager.Instance;
        _eventManager = EventManager.Instance;
        _gameModeManager = GameModeManager.Instance;

        _panel.RegisterUIReloadCallback(Build);
        _panel.gameObject.SetActive(true);
    }

    private void OnEnable()
    {
        _eventManager.ToggleCargoScreen += Toggle;
        _eventManager.UIRight += NavRight;
        _eventManager.UILeft += NavLeft;
        _eventManager.UISubmit += SubmitAction;
    }

    private void OnDisable()
    {
        _eventManager.ToggleCargoScreen -= Toggle;
        _eventManager.UIRight -= NavRight;
        _eventManager.UILeft -= NavLeft;
        _eventManager.UISubmit -= SubmitAction;
    }

    private void Build(PanelRenderer panelRenderer, VisualElement root)
    {
        _root = root;
        _root.name = "CargoPanel";
        _root.style.display = DisplayStyle.None;

        _cargoView = _root.Q<CargoView>();
        _cargoView.Init();
    }

    private void Toggle()
    {
        _visible = !_visible;

        if (_visible)
            _cargoView.SetFirstSection();

        _root.style.display = _visible ? DisplayStyle.Flex : DisplayStyle.None;
        _gameModeManager.SetMode(_visible ? GameMode.UI : GameMode.Normal);
    }

    private void NavRight() => _cargoView.NavigateRight();
    private void NavLeft() => _cargoView.NavigateLeft();
    private void SubmitAction()
    {
        if (_cargoView.IsIventorySection)
        {
            GameItem gameItem = _cargoView.Inventory.SelectedItem;

            if (gameItem.IsDefault())
                return;

            if (gameItem.Data.Type == ItemType.Module)
            {
                Toggle();
                _gameModeManager.SetMode(GameMode.Building);
                if (_inventoryManager.Consume(gameItem, 1))
                {
                    _eventManager.SendGameEvent(EventName.InventorySelectModule, gameItem.Data.PrefabPath);
                    _cargoView.Inventory.Refresh();
                }
            }

            return;
        }

        if (_cargoView.IsPartsSection)
        {
            GameItemData itemData = _cargoView.Parts.SelectedPart;

            if (itemData.Type == ItemType.Unknown && itemData.Name == "")
                return;

            if (_inventoryManager.Consume(itemData.Requirements))
            {
                _inventoryManager.Add(itemData, 1);
                _cargoView.Inventory.Refresh();
                _cargoView.Parts.Refresh();
            }

            return;
        }

        if (_cargoView.IsBlueprintsSection)
        {
            GameItemData itemData = _cargoView.Blueprints.CurrentBlueprint.Data;

            if (itemData.Type == ItemType.Unknown && itemData.Name == "")
                return;

            if (_inventoryManager.Consume(itemData.Requirements))
            {
                _inventoryManager.Add(itemData, 1);
                _cargoView.Inventory.Refresh();
                _cargoView.Blueprints.Refresh();
            }
        }
    }
}