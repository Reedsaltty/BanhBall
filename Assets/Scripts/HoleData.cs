using UnityEngine;

/// <summary>
/// Settings for one hole of the course. GameManager (P4) keeps a list of these in play order.
/// </summary>
[CreateAssetMenu(fileName = "HoleData", menuName = "BanhBall/Hole Data")]
public class HoleData : ScriptableObject
{
    [Tooltip("Name shown in the HUD, for example \"Hole 1\".")]
    public string displayName = "Hole 1";

    [Tooltip("Scene to load for this hole. Must be in the Build Profile scene list.")]
    public string sceneName = "Hole1";

    [Tooltip("Target number of shots.")]
    [Min(1)] public int par = 2;
}
