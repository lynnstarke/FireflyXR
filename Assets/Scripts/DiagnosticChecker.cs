using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class DiagnosticChecker : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("=== DIAGNOSTIC CHECK START ===");
        
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogError("[DIAGNOSTIC] No Main Camera found!");
        }
        else
        {
            Debug.Log($"[DIAGNOSTIC] Main Camera found: {mainCam.name}");
            Debug.Log($"[DIAGNOSTIC] Camera clear flags: {mainCam.clearFlags}");
            Debug.Log($"[DIAGNOSTIC] Camera background color: {mainCam.backgroundColor}");
            
            ARCameraManager arCam = mainCam.GetComponent<ARCameraManager>();
            if (arCam == null)
            {
                Debug.LogError("[DIAGNOSTIC] ARCameraManager NOT found on Main Camera!");
            }
            else
            {
                Debug.Log($"[DIAGNOSTIC] ARCameraManager found and enabled: {arCam.enabled}");
            }
        }
        
        GazePersonSelector gazeSelector = FindFirstObjectByType<GazePersonSelector>();
        if (gazeSelector == null)
        {
            Debug.LogError("[DIAGNOSTIC] GazePersonSelector NOT found!");
        }
        else
        {
            Debug.Log($"[DIAGNOSTIC] GazePersonSelector found");
            Debug.Log($"[DIAGNOSTIC] Max distance: {gazeSelector.maxDistance}");
            Debug.Log($"[DIAGNOSTIC] Label prefab: {(gazeSelector.labelPrefab != null ? gazeSelector.labelPrefab.name : "NULL")}");
        }
        
        GazeSelectable selectable = FindFirstObjectByType<GazeSelectable>();
        if (selectable == null)
        {
            Debug.LogError("[DIAGNOSTIC] GazeSelectable NOT found!");
        }
        else
        {
            Debug.Log($"[DIAGNOSTIC] GazeSelectable found on: {selectable.gameObject.name}");
            Debug.Log($"[DIAGNOSTIC] Layer: {LayerMask.LayerToName(selectable.gameObject.layer)}");
            Debug.Log($"[DIAGNOSTIC] Air Quality: {selectable.airQuality}");
            Debug.Log($"[DIAGNOSTIC] Heart Rate: {selectable.heartRate}");
        }
        
       // PassthroughManager ptManager = FindFirstObjectByType<PassthroughManager>();
       // if (ptManager == null)
      //  {
       //     Debug.LogError("[DIAGNOSTIC] PassthroughManager NOT found!");
       // }
       // else
       // {
       //     Debug.Log($"[DIAGNOSTIC] PassthroughManager found");
      //  }
        
        Debug.Log("=== DIAGNOSTIC CHECK END ===");
    }
}
