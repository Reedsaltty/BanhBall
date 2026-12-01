using System;
using UnityEngine;

/// <summary>
/// Drag-to-shoot input. Stub: the events below are the agreed interface so the aim line (P3)
/// and GameManager (P4) can subscribe now. The drag logic arrives with issue #3.
/// To lock input after a win, disable this component.
/// </summary>
[RequireComponent(typeof(BallController))]
public class ShotInput : MonoBehaviour
{
#pragma warning disable 0067 // events are not raised until #3 lands
    /// <summary>Raised every frame while dragging: shot direction (normalized) and power 0..1.</summary>
    public event Action<Vector2, float> OnAim;

    /// <summary>Raised when the drag ends, whether or not a shot was fired.</summary>
    public event Action OnAimEnd;

    /// <summary>Raised when a shot is fired.</summary>
    public event Action OnShot;
#pragma warning restore 0067
}
