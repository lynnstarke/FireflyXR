using UnityEngine;
using UnityEngine.XR;

public class SimpleControllerInput : MonoBehaviour
{
    [Header("Feature Reference")]
    public SmokeObstacleFeature smokeFeature;
    
    [Header("Controller Settings")]
    [Tooltip("Welcher Controller: Right oder Left")]
    public XRNode controllerNode = XRNode.RightHand;
    
    [Header("Button Auswahl")]
    [Tooltip("Primary = A-Button (rechts) oder X-Button (links)")]
    public bool usePrimaryButton = true;
    
    [Tooltip("Secondary = B-Button (rechts) oder Y-Button (links)")]
    public bool useSecondaryButton = false;
    
    [Tooltip("Menu Button")]
    public bool useMenuButton = false;
    
    private InputDevice controller;
    private bool wasPressed = false;
    
    void Start()
    {
        if (smokeFeature == null)
        {
            smokeFeature = GetComponent<SmokeObstacleFeature>();
        }
        
        controller = InputDevices.GetDeviceAtXRNode(controllerNode);
        Debug.Log($"[SimpleControllerInput] Bereit! Drücke den Button am {(controllerNode == XRNode.RightHand ? "rechten" : "linken")} Controller.");
    }
    
    void Update()
    {
        if (!controller.isValid)
        {
            controller = InputDevices.GetDeviceAtXRNode(controllerNode);
            if (Time.frameCount % 300 == 0)
            {
                Debug.LogWarning($"[SimpleControllerInput] Controller {controllerNode} noch nicht gefunden!");
            }
            return;
        }
        
        bool isPressed = false;
        
        if (usePrimaryButton)
        {
            controller.TryGetFeatureValue(CommonUsages.primaryButton, out isPressed);
        }
        else if (useSecondaryButton)
        {
            controller.TryGetFeatureValue(CommonUsages.secondaryButton, out isPressed);
        }
        else if (useMenuButton)
        {
            controller.TryGetFeatureValue(CommonUsages.menuButton, out isPressed);
        }
        
        if (isPressed && !wasPressed)
        {
            Debug.Log($"[SimpleControllerInput] ✅ Button gedrückt erkannt!");
            if (smokeFeature != null)
            {
                smokeFeature.ToggleFeature();
                string status = smokeFeature.IsActive() ? "AN" : "AUS";
                Debug.Log($"[SimpleControllerInput] Rauch-Feature: {status}");
            }
            else
            {
                Debug.LogError("[SimpleControllerInput] ❌ smokeFeature ist NULL!");
            }
        }
        
        wasPressed = isPressed;
    }
}
