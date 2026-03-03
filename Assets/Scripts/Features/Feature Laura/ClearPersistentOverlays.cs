using UnityEngine;
using UnityEngine.UI;

public class ClearPersistentOverlays : MonoBehaviour
{
    void Start()
    {
        ClearSmokeOverlays();
    }

    void ClearSmokeOverlays()
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>(true);
        
        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains("SmokeOverlay") || obj.name.Contains("Smoke"))
            {
                Canvas canvas = obj.GetComponent<Canvas>();
                if (canvas != null)
                {
                    Debug.Log($"Destroying persistent overlay: {obj.name}");
                    Destroy(obj);
                }
            }
        }
    }
}
