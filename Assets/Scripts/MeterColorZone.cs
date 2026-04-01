using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the color-zone gradient bar for the Bowling Meter at runtime.
/// Attach to the MeterBar GameObject (the colored vertical bar).
///
/// Zone layout (top to bottom, mirrored):
///   Red     0%   (edges)
///   Yellow  ~40%
///   Green   ~70%
///   Blue    100% (center)
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class MeterColorZone : MonoBehaviour
{
    [Header("Zone Images (assign or auto-create)")]
    [Tooltip("If true, creates zone Image children at runtime. " +
             "If false, assign _zoneImages manually.")]
    [SerializeField] private bool autoCreateZones = true;

    [Header("Manual Zones (used if autoCreate = false)")]
    [SerializeField] private Image[] zoneImages;   // top->bottom order

    [Header("Zone Colors")]
    [SerializeField] private Color redColor = new Color(0.9f, 0.1f, 0.1f);
    [SerializeField] private Color yellowColor = new Color(0.95f, 0.8f, 0.1f);
    [SerializeField] private Color greenColor = new Color(0.1f, 0.85f, 0.2f);
    [SerializeField] private Color blueColor = new Color(0.1f, 0.4f, 0.9f);

    // Zone heights as fractions of total bar (must sum to 1.0)
    // Layout (top half -> mirrored bottom half):
    //   Red    12.5%
    //   Yellow 12.5%
    //   Green  12.5%
    //   Blue   12.5%    center top half
    //   Blue   12.5%   center bottom half
    //   Green  12.5%
    //   Yellow 12.5%
    //   Red    12.5%

    private static readonly float[] ZoneHeightFractions =
        { 0.125f, 0.125f, 0.125f, 0.125f, 0.125f, 0.125f, 0.125f, 0.125f };

    private static readonly int ZoneCount = 8;

    private void Awake()
    {
        if (autoCreateZones)
            BuildZonesAtRuntime();
        else
            ApplyColorsToManualZones();
    }

    private void BuildZonesAtRuntime()
    {
        // Remove any pre-existing children
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        RectTransform barRect = GetComponent<RectTransform>();
        float totalHeight = barRect.rect.height;
        float totalWidth = barRect.rect.width;

        Color[] colors = GetZoneColors();

        float yOffset = totalHeight * 0.5f; // start from top

        for (int i = 0; i < ZoneCount; i++)
        {
            float zoneHeight = totalHeight * ZoneHeightFractions[i];
            yOffset -= zoneHeight * 0.5f;

            GameObject zoneGO = new GameObject($"Zone_{i}_{colors[i].ToString()}");
            zoneGO.transform.SetParent(transform, false);

            Image img = zoneGO.AddComponent<Image>();
            img.color = colors[i];
            img.raycastTarget = false;

            RectTransform rt = zoneGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(totalWidth, zoneHeight);
            rt.anchoredPosition = new Vector2(totalWidth * 0f, yOffset);

            yOffset -= zoneHeight * 0.5f;
        }
    }

    private void ApplyColorsToManualZones()
    {
        if (zoneImages == null || zoneImages.Length != ZoneCount)
        {
            Debug.LogWarning("[MeterColorZone] Expected 8 zone images.");
            return;
        }

        Color[] colors = GetZoneColors();
        for (int i = 0; i < ZoneCount; i++)
        {
            if (zoneImages[i] != null)
                zoneImages[i].color = colors[i];
        }
    }

    /// <summary>
    /// Returns 8 colors from top to bottom:
    /// Red, Yellow, Green, Blue, Blue, Green, Yellow, Red
    /// </summary>
    private Color[] GetZoneColors()
    {
        return new Color[]
        {
            redColor,
            yellowColor,
            greenColor,
            blueColor,
            blueColor,
            greenColor,
            yellowColor,
            redColor
        };
    }

    public Color GetColorForStrength(float strength)
    {
        // strength 0 -> red, 0.4 -> yellow, 0.7 -> green, 1.0 -> blue
        if (strength >= 1.0f) return blueColor;
        if (strength >= 0.7f) return Color.Lerp(greenColor, blueColor, (strength - 0.7f) / 0.3f);
        if (strength >= 0.4f) return Color.Lerp(yellowColor, greenColor, (strength - 0.4f) / 0.3f);
        return Color.Lerp(redColor, yellowColor, strength / 0.4f);
    }
}