using UnityEngine;

[CreateAssetMenu(fileName = "CleanableData", menuName = "PlanetCleaner/Cleanable Data")]
public class CleanableData : ScriptableObject
{
    public string cleanableName;
    public float health;
    public int coin;
    public int space;
    public AudioClip cleanSound;
    public AudioClip completeSound;
}
