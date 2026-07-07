using UnityEngine;

[CreateAssetMenu(fileName = "PartBlueprintData", menuName = "Scriptable Objects/Game Items/Part Blueprint Data")]
public class PartBlueprintData : ScriptableObject
{
    public Texture2D Texture => _texture;

    [SerializeField] private Texture2D _texture;
}
