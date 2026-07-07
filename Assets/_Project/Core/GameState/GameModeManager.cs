using UnityEngine;

public enum GameMode
{
    Normal,
    Building,
    UI,
}

public class GameModeManager : Singleton<GameModeManager>
{
    public GameMode CurrentMode => _state.Current;
    private EventManager _eventManager;
    [SerializeField] private PlayerInteractor _playerInteractor;
    [SerializeField] private PlayerBuilder _playerBuilder;
    [SerializeField] private GameStateData _state;

    private void Awake()
    {
        _eventManager = EventManager.Instance;
        _state.Current = GameMode.Normal;
        _playerInteractor.enabled = true;
        _playerBuilder.enabled = false;
    }

    private void OnDisable()
    {
        _state.Current = GameMode.Normal;
    }

    public void ToggleBuildingMode() => SetMode(
        _state.Current == GameMode.Building ? GameMode.Normal : GameMode.Building
    );

    public void SetMode(GameMode mode)
    {
        if (_state.Current == mode)
            return;

        _state.Current = mode;
        switch (mode)
        {
            case GameMode.Normal:
                SetNormalMode();
                break;
            case GameMode.Building:
                SetBuildingMode();
                break;
            case GameMode.UI:
                SetUIMode();
                break;
        }
    }

    private void SetNormalMode()
    {
        _playerInteractor.enabled = true;
        _playerBuilder.enabled = false;
        Cursor.visible = false;
    }

    private void SetUIMode()
    {
        _playerInteractor.enabled = false;
        _playerBuilder.enabled = false;
        Cursor.visible = true;
    }

    private void SetBuildingMode()
    {
        _playerInteractor.enabled = false;
        _playerBuilder.enabled = true;
        Cursor.visible = false;
    }
}