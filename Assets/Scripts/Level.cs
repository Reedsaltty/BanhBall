using UnityEngine;

/// <summary>
/// One level inside Game.unity: its data, where the ball starts, and its hole.
/// Put it on each level root (Level1, Level2, Level3 under Levels).
/// </summary>
public class Level : MonoBehaviour
{
    [Tooltip("Name and par shown in the HUD")]
    public HoleData data;

    [Tooltip("Empty child where the ball starts")]
    public Transform ballStart;

    [Tooltip("The Hole prefab in this level")]
    public Hole hole;
}
