using UnityEngine;
using System.Collections.Generic;

public class PassthroughDebugger : MonoBehaviour
{
    private OVRManager ovrManager;
    private List<OVRPassthroughLayer> passthroughLayers = new List<OVRPassthroughLayer>();
    private Camera mainCamera;
    
    void Start()
    {
        ovrManager = FindFirstObjectByType<OVRManager>();
        passthroughLayers.AddRange(FindObjectsByType<OVRPassthroughLayer>(FindObjectsSortMode.None));
        mainCamera = Camera.main;
        
        Debug.Log("========================================");
        Debug.Log("=== PASSTHROUGH DIAGNOSTICS ===");
        Debug.Log("========================================");
        
        if (ovrManager != null)
        {
            Debug.Log($"✅ OVRManager gefunden");
            Debug.Log($"   Passthrough enabled: {ovrManager.isInsightPassthroughEnabled}");
            Debug.Log($"   Tracking Origin: {ovrManager.trackingOriginType}");
        }
        else
        {
            Debug.LogError("❌ OVRManager NICHT gefunden!");
        }
        
        Debug.Log($"\n📦 OVRPassthroughLayer gefunden: {passthroughLayers.Count}");
        for (int i = 0; i < passthroughLayers.Count; i++)
        {
            var layer = passthroughLayers[i];
            Debug.Log($"   [{i}] {layer.gameObject.name} - Hidden: {layer.hidden}, Opacity: {layer.textureOpacity}");
        }
        
        if (mainCamera != null)
        {
            Debug.Log($"\n✅ Haupt-Kamera gefunden: {mainCamera.gameObject.name}");
            Debug.Log($"   Clear Flags: {mainCamera.clearFlags}");
            Debug.Log($"   Background: {mainCamera.backgroundColor}");
            Debug.Log($"   Near Clip: {mainCamera.nearClipPlane}");
            Debug.Log($"   Far Clip: {mainCamera.farClipPlane}");
            Debug.Log($"   Stereo Target: {mainCamera.stereoTargetEye}");
            Debug.Log($"   Culling Mask: {LayerMask.LayerToName(mainCamera.cullingMask)}");
        }
        else
        {
            Debug.LogError("❌ Haupt-Kamera NICHT gefunden!");
        }
        
        Debug.Log("========================================");
        
        InvokeRepeating(nameof(CheckPassthroughStatus), 2f, 5f);
    }
    
    void CheckPassthroughStatus()
    {
        if (passthroughLayers.Count > 0)
        {
            Debug.Log($"[Passthrough Status] Layers aktiv: {passthroughLayers.Count}");
            foreach (var layer in passthroughLayers)
            {
                if (layer != null)
                {
                    Debug.Log($"  - {layer.gameObject.name}: Active={layer.gameObject.activeInHierarchy}, Hidden={layer.hidden}");
                }
            }
        }
    }
}
