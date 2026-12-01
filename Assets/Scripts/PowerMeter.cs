using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Screen-space power meter bar driven by ShotInput aim events.
/// Shows while aiming, fills 0..1 with power, and hides when the drag ends.
/// </summary>
public class PowerMeter : MonoBehaviour
{
    [Tooltip("Drag-to-shoot input to track. If left empty, finds the ShotInput in the scene.")]
    [SerializeField] ShotInput shotInput;

    [Tooltip("Child bar container toggled visible while aiming")]
    [SerializeField] GameObject meterRoot;

    [Tooltip("Filled UI Image whose fillAmount reflects shot power (0..1)")]
    [SerializeField] Image fillImage;

    [Tooltip("Color at low power")]
    [SerializeField] Color lowPowerColor = new Color(0.25f, 0.9f, 0.45f, 1f);

    [Tooltip("Color at medium power")]
    [SerializeField] Color midPowerColor = new Color(1f, 0.85f, 0.2f, 1f);

    [Tooltip("Color at full power")]
    [SerializeField] Color highPowerColor = new Color(0.95f, 0.25f, 0.25f, 1f);

    void Awake()
    {
        Hide();
    }

    void OnEnable()
    {
        // The whole scene is loaded before OnEnable runs, so the ShotInput can be found here
        Subscribe();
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
        // Inside the dead zone no shot fires, so hide the meter like the aim line does
        if (power <= 0f)
        {
            Hide();
            return;
        }

        float clampedPower = Mathf.Clamp01(power);
        if (meterRoot != null && meterRoot != gameObject && !meterRoot.activeSelf)
        {
            meterRoot.SetActive(true);
        }

        if (fillImage != null)
        {
            fillImage.fillAmount = clampedPower;
            fillImage.color = AimLine.EvaluatePowerColor(clampedPower, lowPowerColor, midPowerColor, highPowerColor);
        }
    }

    void Hide()
    {
        if (fillImage != null) fillImage.fillAmount = 0f;
        if (meterRoot != null && meterRoot != gameObject) meterRoot.SetActive(false);
    }
}
