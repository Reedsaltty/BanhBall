using UnityEngine;

/// <summary>
/// Draws an aim line from the ball along the shot direction while dragging.
/// Length and color scale with shot power, and the line hides inside the dead zone or after release.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class AimLine : MonoBehaviour
{
    [Tooltip("Drag-to-shoot input to visualize. If left empty, finds the ShotInput in the scene.")]
    [SerializeField] ShotInput shotInput;

    [Tooltip("Aim line length (world units) at minimum non-zero power")]
    [Min(0f)][SerializeField] float minLength = 0.6f;

    [Tooltip("Aim line length (world units) at full power")]
    [Min(0.1f)][SerializeField] float maxLength = 3.5f;

    [Tooltip("Line width at the ball")]
    [Min(0.01f)][SerializeField] float startWidth = 0.08f;

    [Tooltip("Line width at the tip")]
    [Min(0.01f)][SerializeField] float endWidth = 0.03f;

    [Tooltip("Color at low power")]
    [SerializeField] Color lowPowerColor = new Color(0.25f, 0.9f, 0.45f, 0.95f);

    [Tooltip("Color at medium power")]
    [SerializeField] Color midPowerColor = new Color(1f, 0.85f, 0.2f, 0.95f);

    [Tooltip("Color at full power")]
    [SerializeField] Color highPowerColor = new Color(0.95f, 0.25f, 0.25f, 0.95f);

    LineRenderer line;
    Material createdMaterial; // only set when this script made the material, so it can clean it up

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = true;
        line.startWidth = startWidth;
        line.endWidth = endWidth;
        EnsureMaterial();
        Hide();
    }

    void OnEnable()
    {
        // The whole scene is loaded before OnEnable runs, so the ShotInput can be found here
        Subscribe();
    }

    void OnDestroy()
    {
        if (createdMaterial != null) Destroy(createdMaterial);
    }

    void OnDisable()
    {
        if (shotInput != null)
        {
            shotInput.OnAim -= HandleAim;
            shotInput.OnAimEnd -= Hide;
        }
        Hide();
    }

    void Subscribe()
    {
        if (shotInput == null) shotInput = FindFirstObjectByType<ShotInput>();
        if (shotInput == null) return;

        shotInput.OnAim -= HandleAim;
        shotInput.OnAimEnd -= Hide;
        shotInput.OnAim += HandleAim;
        shotInput.OnAimEnd += Hide;
    }

    void HandleAim(Vector2 direction, float power)
    {
        if (power <= 0f || direction.sqrMagnitude < 0.0001f)
        {
            Hide();
            return;
        }

        float clampedPower = Mathf.Clamp01(power);
        Vector3 origin = shotInput.transform.position;
        origin.z = 0f;

        float length = Mathf.Lerp(minLength, maxLength, clampedPower);
        Vector3 tip = origin + (Vector3)(direction.normalized * length);

        line.SetPosition(0, origin);
        line.SetPosition(1, tip);

        Color baseColor = EvaluatePowerColor(clampedPower, lowPowerColor, midPowerColor, highPowerColor);
        Color tipColor = baseColor;
        tipColor.a *= 0.65f;
        line.startColor = baseColor;
        line.endColor = tipColor;
        line.enabled = true;
    }

    void Hide()
    {
        if (line != null) line.enabled = false;
    }

    void EnsureMaterial()
    {
        if (line.sharedMaterial != null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
        if (shader != null) line.sharedMaterial = createdMaterial = new Material(shader);
    }

    /// <summary>Interpolate a 3-stop color ramp (low to mid to high) for normalized power in 0..1.</summary>
    public static Color EvaluatePowerColor(float power, Color low, Color mid, Color high)
    {
        float t = Mathf.Clamp01(power);
        return t < 0.5f
            ? Color.Lerp(low, mid, t * 2f)
            : Color.Lerp(mid, high, (t - 0.5f) * 2f);
    }
}
