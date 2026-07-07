using System.Collections.Generic;
using UnityEngine;

public class BlueprintsManager : Singleton<BlueprintsManager>
{
    public GameItemData Current => _current;

    private readonly List<string> _availableByName = new();
    private EventManager _eventManager;
    private GameItemData _current;

    private void Awake()
    {
        _eventManager = EventManager.Instance;
    }

    private void OnEnable()
    {
        _eventManager.NewBlueprint += AddNewBlueprint;
    }

    private void OnDisable()
    {
        _eventManager.NewBlueprint -= AddNewBlueprint;
    }

    private void AddNewBlueprint(object sender, object e)
    {
        GameItemData data = (GameItemData)e;

        if (_availableByName.Exists(i => i == data.Name))
        {
            return;
        }

        _availableByName.Add(data.Name);
        _current = data;
    }
}