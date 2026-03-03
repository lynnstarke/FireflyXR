using UnityEngine;

public class GazePersonFeature : MonoBehaviour
{
    private void OnEnable()
    {
        Debug.Log("🟢 GazePerson Feature Enabled");
    }

    private void OnDisable()
    {
        Debug.Log("🔴 GazePerson Feature Disabled - Resetting");
        ResetFeature();
    }

    private void ResetFeature()
    {
        PersonLabel[] labels = FindObjectsByType<PersonLabel>(FindObjectsSortMode.None);
        foreach (var label in labels)
        {
            if (label != null)
            {
                Destroy(label.gameObject);
            }
        }

        GazeSelectable[] selectables = FindObjectsByType<GazeSelectable>(FindObjectsSortMode.None);
        foreach (var selectable in selectables)
        {
            if (selectable != null)
            {
                selectable.attachedLabel = null;
            }
        }

        Debug.Log("✅ GazePerson reset complete");
    }
}
