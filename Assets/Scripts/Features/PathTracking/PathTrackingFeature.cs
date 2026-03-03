using UnityEngine;
using PathTracking;

public class PathTrackingFeature : MonoBehaviour
{
    private void OnEnable()
    {
        Debug.Log("🟢 PathTracking Feature Enabled");
    }

    private void OnDisable()
    {
        Debug.Log("🔴 PathTracking Feature Disabled - Resetting");
        ResetFeature();
    }

    private void ResetFeature()
    {
        LineRenderer[] lines = GetComponentsInChildren<LineRenderer>();
        foreach (var line in lines)
        {
            if (line != null)
            {
                line.positionCount = 0;
            }
        }

        PathHUD[] huds = GetComponentsInChildren<PathHUD>();
        foreach (var hud in huds)
        {
            if (hud != null)
            {
                TMPro.TextMeshProUGUI[] texts = hud.GetComponentsInChildren<TMPro.TextMeshProUGUI>();
                foreach (var text in texts)
                {
                    if (text.name.Contains("Distance")) text.text = "Distance: 0m";
                    if (text.name.Contains("Time")) text.text = "Time: 0s";
                }
            }
        }

        Debug.Log("✅ PathTracking reset complete");
    }
}
