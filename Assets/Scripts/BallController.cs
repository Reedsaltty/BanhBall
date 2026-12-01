using UnityEngine;

/// <summary>
/// The ball. Physics settings (damping, bounce) live on the Rigidbody2D and collider;
/// this script reports when the ball has stopped and snaps tiny speeds to zero so it never creeps.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class BallController : MonoBehaviour
{
    [Tooltip("Below this speed (units per second) the ball counts as stopped and is snapped to zero")]
    [Min(0f)][SerializeField] float stopThreshold = 0.05f;

    Rigidbody2D body;

    public Rigidbody2D Body => body;

    public bool IsStopped => body.linearVelocity.sqrMagnitude < stopThreshold * stopThreshold;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Damping alone never reaches exactly zero, so finish the job once the ball is slow enough
        if (IsStopped)
        {
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
        }
    }

    /// <summary>Teleport the ball to <paramref name="pos"/> and stop it. Used to restart a hole.</summary>
    public void ResetTo(Vector2 pos)
    {
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.position = pos;
        transform.position = pos;
    }
}
