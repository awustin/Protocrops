using UnityEngine;
using UnityEngine.SceneManagement;

public enum SceneName
{
    Operations,
    Gameplay,
    UI,
    Level,
    LoadMenu
}
public class Bootstrap : Singleton<Bootstrap>
{
    private string Gameplay => SceneName.Gameplay.ToString();
    private string UI => SceneName.UI.ToString();
    private string Level => SceneName.Level.ToString();
    private string LoadMenu => SceneName.LoadMenu.ToString();

    private EventManager _eventManager;


    private void Awake()
    {
        BootstrapGame();
        _eventManager = EventManager.Instance;
    }

    private void OnEnable()
    {
        _eventManager.StartGame += UnloadMenuAndStartGame;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        _eventManager.StartGame -= UnloadMenuAndStartGame;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void BootstrapGame()
    {
        Scene gameplayScene = SceneManager.GetSceneByName(Gameplay);
        bool hasGameplay = gameplayScene.IsValid();
        bool hasUI = SceneManager.GetSceneByName(UI).IsValid();
        bool hasLevel = SceneManager.GetSceneByName(Level).IsValid();
        bool hasLoadMenu = SceneManager.GetSceneByName(LoadMenu).IsValid();

        if (!hasGameplay && !hasUI && !hasLevel)
        {
            if (!hasLoadMenu)
                SceneManager.LoadScene(LoadMenu, LoadSceneMode.Additive);

            return;
        }

        if (!hasGameplay) SceneManager.LoadScene(Gameplay, LoadSceneMode.Additive);
        if (!hasUI) SceneManager.LoadScene(UI, LoadSceneMode.Additive);
        if (!hasLevel) SceneManager.LoadScene(Level, LoadSceneMode.Additive);
    }

    private void UnloadMenuAndStartGame()
    {
        SceneManager.LoadScene(Gameplay, LoadSceneMode.Additive);
        SceneManager.LoadScene(UI, LoadSceneMode.Additive);
        SceneManager.LoadScene(Level, LoadSceneMode.Additive);
        SceneManager.UnloadSceneAsync("LoadMenu");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == Gameplay)
        {
            SceneManager.SetActiveScene(scene);
        }
    }
}