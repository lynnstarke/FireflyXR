using UnityEngine;
using UnityEngine.UI;

public class SmokeOverlayController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image smokeImage;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Smoke Appearance")]
    [SerializeField] private Color smokeColor = new Color(0.1f, 0.1f, 0.1f, 0.5f);
    [SerializeField] private float noiseSpeed = 0.5f;
    [SerializeField] private float noiseScale = 2f;

    private float targetOpacity = 0f;
    private float currentOpacity = 0f;
    private float fadeSpeed = 1f;
    private bool isAnimating = false;

    private void Awake()
    {
        if (smokeImage == null)
        {
            smokeImage = GetComponentInChildren<Image>();
            if (smokeImage != null)
                Debug.Log("[SmokeOverlayController] Auto-gefunden: smokeImage");
        }

        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup != null)
                Debug.Log("[SmokeOverlayController] Auto-gefunden: canvasGroup");
        }

        if (smokeImage != null)
        {
            smokeImage.color = smokeColor;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
    }

    private void Update()
    {
        if (isAnimating)
        {
            currentOpacity = Mathf.MoveTowards(currentOpacity, targetOpacity, fadeSpeed * Time.deltaTime);
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = currentOpacity;
            }

            if (Mathf.Approximately(currentOpacity, targetOpacity))
            {
                isAnimating = false;
            }
        }

        if (currentOpacity > 0f && smokeImage != null)
        {
            float noise = Mathf.PerlinNoise(Time.time * noiseSpeed, 0f) * 0.1f;
            Color newColor = smokeColor;
            newColor.a = smokeColor.a;
            smokeImage.color = newColor;
        }
    }

    public void SetSmokeActive(bool active, float intensity, float speed)
    {
        Debug.Log($"[SmokeOverlayController] SetSmokeActive({active}, intensity={intensity})");
        
        gameObject.SetActive(active);
        targetOpacity = active ? intensity : 0f;
        fadeSpeed = speed;
        isAnimating = true;
        
        if (active && canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            currentOpacity = 0f;
            Debug.Log($"[SmokeOverlayController] ✅ Canvas aktiviert, starte Fade-In zu {intensity}");
        }
        else if (!active)
        {
            Debug.Log($"[SmokeOverlayController] ❌ Canvas wird deaktiviert");
        }
    }

    public void SetSmokeIntensity(float intensity)
    {
        targetOpacity = Mathf.Clamp01(intensity);
        isAnimating = true;
    }

    public void SetSmokeColor(Color color)
    {
        smokeColor = color;
        if (smokeImage != null)
        {
            smokeImage.color = smokeColor;
        }
    }
}