using UnityEngine;

public class PassthroughManager : MonoBehaviour
{
    [SerializeField] private OVRPassthroughLayer passthroughLayer;
    [SerializeField] private Camera centerEyeCamera;
    
    void Start()
    {
        if (passthroughLayer == null)
        {
            passthroughLayer = FindFirstObjectByType<OVRPassthroughLayer>();
        }
        
        if (centerEyeCamera == null)
        {
            centerEyeCamera = OVRManager.FindMainCamera();
        }
        
        EnablePassthrough();
    }
    
    void EnablePassthrough()
    {
        if (OVRManager.IsInsightPassthroughInitialized())
        {
            Debug.Log("Passthrough initialized successfully!");
            if (passthroughLayer != null)
            {
                passthroughLayer.textureOpacity = 1f;
                passthroughLayer.hidden = false;
            }
            
            if (centerEyeCamera != null)
            {
                centerEyeCamera.clearFlags = CameraClearFlags.SolidColor;
                centerEyeCamera.backgroundColor = new Color(0, 0, 0, 0);
            }
        }
        else
        {
            Debug.LogWarning("Passthrough not initialized. Make sure 'Insight Passthrough' is enabled in OVRManager and supported on your device.");
        }
    }
}
