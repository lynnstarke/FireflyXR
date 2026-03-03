using UnityEngine;
using TMPro;

public class PersonLabel : MonoBehaviour
{
    [Header("Target to follow")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 2.0f, 0);

    [Header("UI")]
    public TextMeshProUGUI airQualityText;
    public TextMeshProUGUI heartRateText;

    void LateUpdate()
    {
        if (target == null) return;

        transform.position = target.position + offset;

        Camera cam = Camera.main;
        if (cam != null)
        {
            transform.LookAt(
                transform.position + cam.transform.rotation * Vector3.forward,
                cam.transform.rotation * Vector3.up
            );
        }
    }

    public void SetInfo(string airQuality, string heartRate)
    {
        if (airQualityText != null)
        {
            airQualityText.text = airQuality;
        }

        if (heartRateText != null)
        {
            heartRateText.text = heartRate;
        }
    }
}
