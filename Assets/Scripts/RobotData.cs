using UnityEngine;

[CreateAssetMenu(fileName = "RobotData", menuName = "PlanetCleaner/Robot Data")]
public class RobotData : ScriptableObject
{
    public string robotName;
    public float moveSpeed;
    public float cleanPower;
    public int capacity;
}
