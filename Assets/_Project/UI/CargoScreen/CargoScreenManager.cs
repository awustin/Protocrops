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

            return;
        }
    }
}