using UnityEngine;

public class SmokeFeatureTester : MonoBehaviour
{
    [Header("References")]
    public SmokeObstacleFeature smokeFeature;

    [Header("Test Controls")]
    [Tooltip("Press T to toggle the feature")]
    public KeyCode toggleKey = KeyCode.T;
    
    [Tooltip("Press 1-5 to set smoke intensity levels")]
    public bool enableIntensityControls = true;

    private void Update()
    {
        if (smokeFeature == null)
            return;

        if (Input.GetKeyDown(toggleKey))
        {
            smokeFeature.ToggleFeature();
            Debug.Log($"Smoke Feature Toggled: {(smokeFeature.IsActive() ? "ON" : "OFF")}");
        }

        if (enableIntensityControls)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                smokeFeature.SetSmokeIntensity(0.2f);
                Debug.Log("Smoke Intensity: Light (20%)");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                smokeFeature.SetSmokeIntensity(0.4f);
                Debug.Log("Smoke Intensity: Medium (40%)");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                smokeFeature.SetSmokeIntensity(0.6f);
                Debug.Log("Smoke Intensity: Heavy (60%)");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                smokeFeature.SetSmokeIntensity(0.8f);
                Debug.Log("Smoke Intensity: Very Heavy (80%)");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                smokeFeature.SetSmokeIntensity(1.0f);
                Debug.Log("Smoke Intensity: Pitch Black (100%)");
            }
        }
    }

    private void OnGUI()
    {
        if (smokeFeature == null)
            return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label("=== SMOKE FEATURE TESTER ===");
        GUILayout.Label($"Status: {(smokeFeature.IsActive() ? "ACTIVE" : "INACTIVE")}");
        GUILayout.Label($"Press [{toggleKey}] to Toggle");
        GUILayout.Label("Press [1-5] for Intensity:");
        GUILayout.Label("  1 = Light, 2 = Medium, 3 = Heavy");
        GUILayout.Label("  4 = Very Heavy, 5 = Pitch Black");
        GUILayout.EndArea();
    }
}
