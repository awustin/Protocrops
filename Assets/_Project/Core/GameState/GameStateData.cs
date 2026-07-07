using Unity.Properties;
using UnityEngine;

[CreateAssetMenu(fileName = "GameStateData", menuName = "Scriptable Objects/GameStateData", order = 0)]
public class GameStateData : ScriptableObject
{
    [CreateProperty] public GameMode Current = GameMode.Normal;
    [CreateProperty] public float BioScore = 0f;
}