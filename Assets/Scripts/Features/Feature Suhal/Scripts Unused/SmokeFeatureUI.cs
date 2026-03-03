using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SmokeFeatureUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SmokeObstacleFeature smokeFeature;

    [Header("UI Elements")]
    [SerializeField] private Button toggleButton;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Slider intensitySlider;
    [SerializeField] private TextMeshProUGUI intensityText;

    private bool isActive = false;

    private void Awake()
    {
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(OnToggleButtonClicked);
        }

        if (intensitySlider != null)
        {
            intensitySlider.onValueChanged.AddListener(OnIntensityChanged);
            intensitySlider.value = 0.85f;
        }

        UpdateUI();
    }

    private void OnToggleButtonClicked()
    {
        if (smokeFeature != null)
        {
            smokeFeature.ToggleFeature();
            isActive = !isActive;
            UpdateUI();
        }
    }

    private void OnIntensityChanged(float value)
    {
        if (smokeFeature != null)
        {
            smokeFeature.SetSmokeIntensity(value);
        }

        if (intensityText != null)
        {
            intensityText.text = $"Intensity: {(value * 100f):F0}%";
        }
    }

    private void UpdateUI()
    {
        if (statusText != null)
        {
            statusText.text = isActive ? "SMOKE: ON" : "SMOKE: OFF";
            statusText.color = isActive ? Color.red : Color.green;
        }

        if (toggleButton != null)
        {
            TextMeshProUGUI buttonText = toggleButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = isActive ? "Deactivate Smoke" : "Activate Smoke";
            }
        }
    }
}