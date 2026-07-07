using System;
using UnityEngine;

public enum ItemType
{
    Unknown,
}

[CreateAssetMenu(fileName = "GameItemData", menuName = "Scriptable Objects/Game Items/Game Item Data")]
public class GameItemData :
    ScriptableObject, IDefaultable<GameItemData>, IInventoriable, IEquatable<GameItemData>
{
    public int Id => _id;
    public string Name => _name;
    public string DisplayName => _displayName;
    public ItemType Type => _type;
    public string PrefabPath => _prefabPath;


    [SerializeField] public int _id = -1;
    [SerializeField] private string _name = "";
    [SerializeField] private string _displayName = "";
    [SerializeField] private ItemType _type = ItemType.Unknown;
    [SerializeField] private string _prefabPath = "";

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