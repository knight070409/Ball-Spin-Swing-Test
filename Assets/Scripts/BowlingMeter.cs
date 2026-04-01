using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Vertical bowling control meter.
/// The indicator oscillates top?bottom?top.
/// Center (blue zone) = 100% strength. Edges (red) = 0%.
/// Meter is symmetrical — distance from center determines strength.
/// </summary>
public class BowlingMeter : MonoBehaviour
{

    [Header("Meter UI")]
    [SerializeField] private RectTransform indicatorHandle;   // The black horizontal bar that moves
    [SerializeField] private RectTransform meterBar;          // The full colored meter rect

    [Header("Speed")]
    [SerializeField] private float meterSpeed = 300f;         // pixels per second

    [Header("Zone Colors (top to bottom)")]
    [SerializeField] private Color redColor = Color.red;
    [SerializeField] private Color yellowColor = Color.yellow;
    [SerializeField] private Color greenColor = Color.green;
    [SerializeField] private Color blueColor = Color.blue;

    [Header("Debug")]
    [SerializeField, Range(0f, 1f)] private float debugStrength; // read-only preview


    private bool isRunning = false;
    private float direction = 1f;           // 1 = downward, -1 = upward
    private float halfHeight;                 // half the meter bar height
    private float currentY;                   // current local Y of the handle

    private void Awake()
    {
        ValidateReferences();
    }

    private void Update()
    {
        if (!isRunning) return;

        MoveMeterIndicator();
    }


    public void StartMeter()
    {
        if (meterBar == null || indicatorHandle == null) return;

        halfHeight = meterBar.rect.height * 0.5f;
        currentY = halfHeight;                      // start at top
        direction = -1f;                              // move downward first
        UpdateHandlePosition();
        isRunning = true;
    }

    public void StopMeter()
    {
        isRunning = false;

        float strength = CalculateStrength(currentY);
        debugStrength = strength;

        BowlingManager.Instance?.OnMeterStopped(strength);
    }

    public void ResetMeter()
    {
        isRunning = false;
        currentY = 0f; // reset 
        UpdateHandlePosition();
        debugStrength = 0f;
    }

    /// <summary>
    /// Call this from a UI Button's OnClick to stop the meter (alternative to StopMeter).
    /// </summary>
    public void OnMeterButtonPressed()
    {
        if (!isRunning) return;
        StopMeter();
    }

    private void MoveMeterIndicator()
    {
        currentY += direction * meterSpeed * Time.deltaTime;

        // Bounce off top and bottom edges
        if (currentY >= halfHeight)
        {
            currentY = halfHeight;
            direction = -1f;
        }
        else if (currentY <= -halfHeight)
        {
            currentY = -halfHeight;
            direction = 1f;
        }

        UpdateHandlePosition();
    }

    private void UpdateHandlePosition()
    {
        if (indicatorHandle == null) return;
        Vector2 pos = indicatorHandle.anchoredPosition;
        pos.y = currentY;
        indicatorHandle.anchoredPosition = pos;
    }

    /// <summary>
    /// Converts the handle's local Y into a 0–1 strength value.
    /// Center (Y=0) = 1.0, edges (Y=±halfHeight) = 0.0
    /// </summary>
    private float CalculateStrength(float localY)
    {
        if (halfHeight <= 0f) return 0f;
        float normalizedDistance = Mathf.Abs(localY) / halfHeight; // 0 at center, 1 at edge
        return 1f - normalizedDistance;                              // invert: center=1, edge=0
    }

    private void ValidateReferences()
    {
        if (indicatorHandle == null)
            Debug.LogWarning("[BowlingMeter] Indicator Handle is not assigned!");
        if (meterBar == null)
            Debug.LogWarning("[BowlingMeter] Meter Bar is not assigned!");
    }
}