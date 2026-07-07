using System;

public enum EventName
{
    Unknown,
    InteractCommand,
    NPCSpeaks,
    ToggleCargoScreen,
    UIRight,
    UILeft,
    UISubmit,
}

public class EventManager : Singleton<EventManager>
{
    public event Action
        StartGame,
        PauseGame,
        Interact,
        ToggleCargoScreen,
        UIRight,
        UILeft,
        UISubmit;
    public event Action<GameMode> GameMode;
    public event EventHandler<string> NPCSpeaks;

    public void SendStartGame() => StartGame?.Invoke();
    public void SendPauseGame() => PauseGame?.Invoke();
    public void SendInteractCommand() => Interact?.Invoke();
    public void SendToggleCargoScreenCommand() => ToggleCargoScreen?.Invoke();
    public void SendGameModeChange(GameMode mode) => GameMode?.Invoke(mode);

    public void SendGameEvent(EventName name, string str)
    {
        switch (name)
        {
            case EventName.NPCSpeaks:
                NPCSpeaks?.Invoke(this, str);
                break;
            default:
                break;
        }
    }

    public void SendUIEvent(EventName name)
    {
        switch (name)
        {
            case EventName.UIRight:
                UIRight?.Invoke();
                break;
            case EventName.UILeft:
                UILeft?.Invoke();
                break;
            case EventName.UISubmit:
                UISubmit?.Invoke();
                break;
            default:
                break;
        }
    }
}
