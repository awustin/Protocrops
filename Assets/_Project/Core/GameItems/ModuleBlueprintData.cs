using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "ModuleBlueprintData", menuName = "Scriptable Objects/Game Items/Module Blueprint Data")]
public class ModuleBlueprintData : ScriptableObject
{
    public VisualTreeAsset Template => _template;
    public VisualTreeAsset PartTemplate => _partTemplate;

    [SerializeField] private VisualTreeAsset _template;
    [SerializeField] private VisualTreeAsset _partTemplate;
}