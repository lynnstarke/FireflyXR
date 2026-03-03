using UnityEngine;

public class FeatureManager : MonoBehaviour
{
    [Header("Feature Root GameObjects")]
    [SerializeField] private GameObject pathTrackingFeature;
    [SerializeField] private GameObject gazePersonFeature;
    [SerializeField] private GameObject smokeObstacleFeature;

    [Header("Settings")]
    [SerializeField] private int startingFeatureIndex = 0;

    private int currentFeatureIndex = -1;

    void Start()
    {
        if (pathTrackingFeature != null) pathTrackingFeature.SetActive(false);
        if (gazePersonFeature != null) gazePersonFeature.SetActive(false);
        if (smokeObstacleFeature != null) smokeObstacleFeature.SetActive(false);

        ActivateFeature(startingFeatureIndex);
    }

    public void ActivateFeature(int index)
    {
        if (currentFeatureIndex == index)
        {
            Debug.Log($"⚠️ Feature {index} is already active");
            return;
        }

        Debug.Log($"🔄 Switching from feature {currentFeatureIndex} to {index}");

        if (pathTrackingFeature != null) pathTrackingFeature.SetActive(false);
        if (gazePersonFeature != null) gazePersonFeature.SetActive(false);
        if (smokeObstacleFeature != null) smokeObstacleFeature.SetActive(false);

        currentFeatureIndex = index;

        switch (index)
        {
            case 0:
                if (pathTrackingFeature != null)
                {
                    pathTrackingFeature.SetActive(true);
                    Debug.Log("✅ PathTracking Feature Activated");
                }
                break;
            case 1:
                if (gazePersonFeature != null)
                {
                    gazePersonFeature.SetActive(true);
                    Debug.Log("✅ GazePerson Feature Activated");
                }
                break;
            case 2:
                if (smokeObstacleFeature != null)
                {
                    smokeObstacleFeature.SetActive(true);
                    Debug.Log("✅ SmokeObstacle Feature Activated");
                }
                break;
            default:
                Debug.LogWarning($"⚠️ Unknown feature index: {index}");
                break;
        }
    }

    public void ActivatePathTracking() => ActivateFeature(0);
    public void ActivateGazePerson() => ActivateFeature(1);
    public void ActivateSmokeObstacle() => ActivateFeature(2);

    public void CycleToNextFeature()
    {
        int nextIndex = (currentFeatureIndex + 1) % 3;
        ActivateFeature(nextIndex);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) ActivateFeature(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) ActivateFeature(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) ActivateFeature(2);
        if (Input.GetKeyDown(KeyCode.Space)) CycleToNextFeature();
    }
}
