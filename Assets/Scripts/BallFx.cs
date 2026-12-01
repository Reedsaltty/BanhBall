using System.Collections;
using UnityEngine;

/// <summary>
/// Ball polish: a drop shadow, a short squash when the ball hits a wall, and shot and wall-hit sounds.
/// Add it to the Ball prefab. The clips are filled in by default.
/// The ball is drawn by a "Visual" child at runtime, so the squash never changes the collider.
/// </summary>
[RequireComponent(typeof(ShotInput), typeof(SpriteRenderer), typeof(AudioSource))]
public class BallFx : MonoBehaviour
{
    [SerializeField] AudioClip shotClip;
    [SerializeField] AudioClip wallHitClip;

    [Tooltip("Impact speed (units per second) that gives the loudest hit and the biggest squash")]
    [Min(0.01f)][SerializeField] float hardHitSpeed = 12f;

    [Tooltip("Squash amount at a hard hit: 0.3 squeezes the ball to 70% along the hit direction")]
    [Range(0f, 0.5f)][SerializeField] float maxSquash = 0.3f;

    [Min(0.01f)][SerializeField] float squashTime = 0.12f;

    [Tooltip("Shadow offset in world units")]
    [SerializeField] Vector2 shadowOffset = new(0.06f, -0.08f);

    [SerializeField] Color shadowColor = new(0f, 0f, 0f, 0.35f);

    AudioSource sfx;
    ShotInput shotInput;
    Transform visual;
    Transform shadow;
    Coroutine squash;

    void Awake()
    {
        // RequireComponent only runs when the component is added in the editor
        if (!TryGetComponent(out sfx)) sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        shotInput = GetComponent<ShotInput>();

        SpriteRenderer body = GetComponent<SpriteRenderer>();
        visual = MakeChild("Visual", body, body.color, body.sortingOrder);
        shadow = MakeChild("Shadow", body, shadowColor, body.sortingOrder - 1);
        body.enabled = false;
    }

    void OnEnable() => shotInput.OnShot += PlayShot;

    void OnDisable() => shotInput.OnShot -= PlayShot;

    void LateUpdate()
    {
        // World-space offset, so the shadow keeps falling the same way
        shadow.position = (Vector2)transform.position + shadowOffset;
    }

    void PlayShot() => sfx.PlayOneShot(shotClip);

    void OnCollisionEnter2D(Collision2D hit)
    {
        float strength = Mathf.Clamp01(hit.relativeVelocity.magnitude / hardHitSpeed);
        if (strength < 0.05f) return;

        sfx.PlayOneShot(wallHitClip, strength);
        if (squash != null) StopCoroutine(squash);
        squash = StartCoroutine(Squash(hit.GetContact(0).normal, strength * maxSquash));
    }

    IEnumerator Squash(Vector2 normal, float amount)
    {
        // Turn the visual so its x axis points along the hit, then squeeze x and bulge y
        visual.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg);
        for (float t = 0f; t < squashTime; t += Time.deltaTime)
        {
            float k = amount * Mathf.Sin(Mathf.PI * t / squashTime);
            visual.localScale = new Vector3(1f - k, 1f + k * 0.5f, 1f);
            yield return null;
        }
        visual.localScale = Vector3.one;
        visual.localRotation = Quaternion.identity;
        squash = null;
    }

    Transform MakeChild(string childName, SpriteRenderer source, Color color, int order)
    {
        var child = new GameObject(childName).transform;
        child.SetParent(transform, false);
        var sr = child.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = source.sprite;
        sr.color = color;
        sr.sortingLayerID = source.sortingLayerID;
        sr.sortingOrder = order;
        return child;
    }
}
