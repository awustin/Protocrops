using System;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType
{
    Unknown,
    Resource,
    Part,
    Module
}

[CreateAssetMenu(fileName = "GameItemData", menuName = "Scriptable Objects/Game Items/Game Item Data")]
public class GameItemData :
    ScriptableObject, IDefaultable<GameItemData>, IInventoriable, IEquatable<GameItemData>, IRequireable<GameItemData>
{
    public string Name => _name;
    public string DisplayName => _displayName;
    public ItemType Type => _type;
    public string PrefabPath => _prefabPath;
    public PartBlueprintData PartBlueprint => _partBlueprint;
    public ModuleBlueprintData ModuleBlueprint => _moduleBlueprint;
    public IReadOnlyList<ItemAmount<GameItemData>> Requirements => _requirements;


    [SerializeField] private string _name = "";
    [SerializeField] private string _displayName = "";
    [SerializeField] private ItemType _type = ItemType.Unknown;
    [SerializeField] private string _prefabPath = "";
    [SerializeField] private PartBlueprintData _partBlueprint;
    [SerializeField] private ModuleBlueprintData _moduleBlueprint;
    [SerializeField] private List<ItemAmount<GameItemData>> _requirements = new();

    public static GameItemData Default => CreateInstance<GameItemData>();
    public bool Equals(GameItemData other) => other.Name == _name;
    public override int GetHashCode() => _name.GetHashCode();
}

[Serializable]
public struct ItemAmount<T>
{
    public T Item;
    public int Amount;
}