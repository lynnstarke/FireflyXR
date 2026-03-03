using UnityEngine;
using UnityEngine.InputSystem;

public class SmokeObstacleFeature : MonoBehaviour
{
    [Header("Sub-Systems")]
    [SerializeField] private SmokeOverlayController smokeOverlay;
    [SerializeField] private ObstacleDetector obstacleDetector;

    [Header("Smoke Settings")]
    [SerializeField] [Range(0f, 1f)] private float smokeIntensity = 0.5f;
    [SerializeField] private float fadeSpeed = 1f;

    [Header("Input Settings")]
    [SerializeField] private InputActionProperty toggleAction;

    private bool isFeatureActive = false;

    private void Awake()
    {
        if (smokeOverlay == null)
        {
            smokeOverlay = FindFirstObjectByType<SmokeOverlayController>();
            if (smokeOverlay != null)
                Debug.Log("[SmokeObstacleFeature] Auto-gefunden: SmokeOverlayController");
            else
                Debug.LogError("[SmokeObstacleFeature] SmokeOverlayController nicht gefunden!");
        }

        if (obstacleDetector == null)
        {
            obstacleDetector = GetComponentInChildren<ObstacleDetector>();
            if (obstacleDetector != null)
                Debug.Log("[SmokeObstacleFeature] Auto-gefunden: ObstacleDetector");
            else
                Debug.LogError("[SmokeObstacleFeature] ObstacleDetector nicht gefunden!");
        }
    }

    private void Start()
    {
        DisableFeature();
    }

    private void OnEnable()
    {
        if (toggleAction.action != null)
        {
            toggleAction.action.Enable();
            toggleAction.action.performed += OnTogglePerformed;
        }
    }

    private void OnDisable()
    {
        if (toggleAction.action != null)
        {
            toggleAction.action.performed -= OnTogglePerformed;
            toggleAction.action.Disable();
        }
    }

    private void OnTogglePerformed(InputAction.CallbackContext context)
    {
        ToggleFeature();
    }

    public void EnableFeature()
    {
        isFeatureActive = true;
        Debug.Log($"[SmokeObstacleFeature] ✅ Feature AKTIVIERT!");

        if (smokeOverlay != null)
        {
            smokeOverlay.SetSmokeActive(true, smokeIntensity, fadeSpeed);
            Debug.Log($"[SmokeObstacleFeature] Rauch aktiviert (Intensity: {smokeIntensity})");
        }
        else
        {
            Debug.LogError("[SmokeObstacleFeature] ❌ smokeOverlay ist NULL!");
        }

        if (obstacleDetector != null)
        {
            obstacleDetector.enabled = true;
            Debug.Log($"[SmokeObstacleFeature] ObstacleDetector aktiviert");
        }
        else
        {
            Debug.LogError("[SmokeObstacleFeature] ❌ obstacleDetector ist NULL!");
        }
    }

    public void DisableFeature()
    {
        isFeatureActive = false;
        Debug.Log($"[SmokeObstacleFeature] ❌ Feature DEAKTIVIERT!");

        if (smokeOverlay != null)
            smokeOverlay.SetSmokeActive(false, 0f, fadeSpeed);

        if (obstacleDetector != null)
            obstacleDetector.enabled = false;
    }

    public void ToggleFeature()
    {
        if (isFeatureActive)
            DisableFeature();
        else
            EnableFeature();
    }

    public void SetSmokeIntensity(float intensity)
    {
        smokeIntensity = Mathf.Clamp01(intensity);
        if (isFeatureActive && smokeOverlay != null)
            smokeOverlay.SetSmokeIntensity(smokeIntensity);
    }

    public bool IsActive()
    {
        return isFeatureActive;
    }
}
