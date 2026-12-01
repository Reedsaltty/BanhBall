using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Drag-to-shoot. Press anywhere, drag back, release: the ball shoots the opposite way of the drag.
/// A longer drag gives more power. Works with mouse and touch.
/// To lock input after a win, disable this component.
/// </summary>
[RequireComponent(typeof(BallController))]
public class ShotInput : MonoBehaviour
{
    [Tooltip("Drag length (world units) that gives full power")]
    [Min(0.01f)][SerializeField] float maxPull = 3f;

    [Tooltip("Drags shorter than this (world units) do not shoot")]
    [Min(0f)][SerializeField] float deadZone = 0.25f;

    [Tooltip("Ball speed (units per second) at full power")]
    [Min(0f)][SerializeField] float maxShotSpeed = 16f;

    /// <summary>Raised every frame while dragging: shot direction (normalized) and power 0..1. Power is 0 inside the dead zone.</summary>
    public event Action<Vector2, float> OnAim;

    /// <summary>Raised when the drag ends, whether or not a shot was fired.</summary>
    public event Action OnAimEnd;

    /// <summary>Raised when a shot is fired.</summary>
    public event Action OnShot;

    BallController ball;
    Camera cam;
    bool aiming;
    Vector2 startWorld;
    Vector2 pull;

    Vector2 Direction => pull.normalized;

    float Power => pull.magnitude <= deadZone ? 0f : pull.magnitude / maxPull;

    void Awake()
    {
        ball = GetComponent<BallController>();
    }

    void OnDisable()
    {
        // Disabled mid-drag (for example the hole was won): close the aim so the aim line hides
        if (aiming)
        {
            aiming = false;
            OnAimEnd?.Invoke();
        }
    }

    void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        if (!aiming)
        {
            if (!pointer.press.wasPressedThisFrame || !ball.IsStopped || IsPointerOverUI()) return;
            aiming = true;
            startWorld = ScreenToWorld(pointer.position.ReadValue());
        }

        pull = Vector2.ClampMagnitude(startWorld - ScreenToWorld(pointer.position.ReadValue()), maxPull);

        if (pointer.press.isPressed)
        {
            OnAim?.Invoke(Direction, Power);
            return;
        }

        // Released
        aiming = false;
        OnAimEnd?.Invoke();
        if (Power > 0f) Shoot();
    }

    void Shoot()
    {
        Rigidbody2D body = ball.Body;
        body.AddForce(Direction * (Power * maxShotSpeed * body.mass), ForceMode2D.Impulse);
        OnShot?.Invoke();
    }

    Vector2 ScreenToWorld(Vector2 screenPos)
    {
        if (cam == null) cam = Camera.main;
        return cam.ScreenToWorldPoint(screenPos);
    }

    static bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
