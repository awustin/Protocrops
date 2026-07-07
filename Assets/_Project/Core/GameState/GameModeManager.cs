using UnityEngine;

public enum GameMode
{
    Normal,
    UI,
}

public class GameModeManager : Singleton<GameModeManager>
{
    public GameMode CurrentMode => _state.Current;
    [SerializeField] private PlayerInteractor _playerInteractor;
    [SerializeField] private GameStateData _state;

    private void Awake()
    {
        _state.Current = GameMode.Normal;
        _playerInteractor.enabled = true;
    }

    private void OnDisable()
    {
        _state.Current = GameMode.Normal;
    }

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
            case GameMode.UI:
                SetUIMode();
                break;
        }
    }

    private void SetNormalMode()
    {
        _playerInteractor.enabled = true;
        Cursor.visible = false;
    }

    private void SetUIMode()
    {
        _playerInteractor.enabled = false;
        Cursor.visible = true;
    }
}