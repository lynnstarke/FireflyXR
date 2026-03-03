using UnityEngine;

public class AutoConnectVRReferences : MonoBehaviour
{
    private void Start()
    {
        Camera mainCamera = Camera.main;
        
        if (mainCamera == null)
        {
            Debug.LogError("No main camera found in scene!");
            return;
        }
        
        Transform centerEyeTransform = mainCamera.transform;
        
        PersonSpawner spawner = FindAnyObjectByType<PersonSpawner>();
        if (spawner != null && spawner.centerEyeAnchor == null)
        {
            spawner.centerEyeAnchor = centerEyeTransform;
            Debug.Log("Auto-connected PersonSpawner to camera: " + centerEyeTransform.name);
        }
        
        VRGazeDetector gazeDetector = FindAnyObjectByType<VRGazeDetector>();
        if (gazeDetector != null && gazeDetector.centerEyeAnchor == null)
        {
            gazeDetector.centerEyeAnchor = centerEyeTransform;
            Debug.Log("Auto-connected VRGazeDetector to camera: " + centerEyeTransform.name);
        }
    }
}
