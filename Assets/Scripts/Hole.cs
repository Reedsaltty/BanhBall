using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// The goal. A ball that rolls over slowly enough, with its center inside the hole, drops in:
/// the ball stops, slides to the hole center and shrinks, then OnHoleComplete fires.
/// A fast ball rolls over the hole.
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public class Hole : MonoBehaviour
{
    [Tooltip("A ball faster than this (units per second) rolls over the hole")]
    [Min(0f)][SerializeField] float maxSinkSpeed = 5f;

    [Tooltip("How long the drop-in animation takes, in seconds")]
    [Min(0.01f)][SerializeField] float sinkTime = 0.25f;

    /// <summary>Raised once, after the ball has dropped in.</summary>
    public event Action OnHoleComplete;

    CircleCollider2D trigger;
    bool sunk;

    float Radius => trigger.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);

    void Awake()
    {
        trigger = GetComponent<CircleCollider2D>();
        trigger.isTrigger = true;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (sunk || !other.TryGetComponent(out BallController ball)) return;

        Vector2 center = trigger.bounds.center;
        if (ball.Body.linearVelocity.magnitude > maxSinkSpeed) return;
        if (Vector2.Distance(ball.Body.position, center) > Radius) return;

        sunk = true;
        StartCoroutine(Sink(ball, center));
    }

    /// <summary>Ready the hole for another try (restart or replay).</summary>
    public void ResetHole()
    {
        StopAllCoroutines();
        sunk = false;
    }

    IEnumerator Sink(BallController ball, Vector2 center)
    {
        // Lock the ball: no more shots and no more physics
        if (ball.TryGetComponent(out ShotInput input)) input.enabled = false;
        ball.ResetTo(ball.Body.position);
        ball.Body.simulated = false;

        Transform t = ball.transform;
        Vector3 from = t.position;
        Vector3 to = new Vector3(center.x, center.y, from.z);
        Vector3 startScale = t.localScale;

        for (float time = 0f; time < sinkTime; time += Time.deltaTime)
        {
            float k = time / sinkTime;
            t.position = Vector3.Lerp(from, to, k);
            t.localScale = startScale * (1f - k);
            yield return null;
        }

        t.position = to;
        t.localScale = Vector3.zero;
        OnHoleComplete?.Invoke();
    }
}
