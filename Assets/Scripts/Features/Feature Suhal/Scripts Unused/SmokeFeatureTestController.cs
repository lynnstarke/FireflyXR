using UnityEngine;

public class SmokeFeatureTestController : MonoBehaviour
{
    [Header("Feature Reference")]
    public SmokeObstacleFeature smokeFeature;

    [Header("Test Controls (Inspector Only)")]
    [SerializeField] private bool testToggle = false;
    [SerializeField] [Range(0f, 1f)] private float testIntensity = 0.85f;

    private bool lastToggleState = false;
    private float lastIntensity = 0.85f;

    private void Update()
    {
        if (smokeFeature == null)
            return;

        if (testToggle != lastToggleState)
        {
            lastToggleState = testToggle;
            if (testToggle)
            {
                Debug.Log("Enabling Smoke Feature");
                smokeFeature.EnableFeature();
            }
            else
            {
                Debug.Log("Disabling Smoke Feature");
                smokeFeature.DisableFeature();
            }
        }

        if (!Mathf.Approximately(testIntensity, lastIntensity))
        {
            lastIntensity = testIntensity;
            smokeFeature.SetSmokeIntensity(testIntensity);
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            smokeFeature.ToggleFeature();
            Debug.Log($"Smoke Feature Toggled: {(smokeFeature.IsActive() ? "ON" : "OFF")}");
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            smokeFeature.SetSmokeIntensity(0.3f);
            Debug.Log("Smoke Intensity: Light (30%)");
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            smokeFeature.SetSmokeIntensity(0.6f);
            Debug.Log("Smoke Intensity: Medium (60%)");
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            smokeFeature.SetSmokeIntensity(0.85f);
            Debug.Log("Smoke Intensity: Heavy (85%)");
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            smokeFeature.SetSmokeIntensity(0.95f);
            Debug.Log("Smoke Intensity: Near Pitch Black (95%)");
        }
    }
}
