using UnityEngine;

public class GazePersonSelector : MonoBehaviour
{
    [Header("Gaze Settings")]
    public float maxDistance = 10f;
    public LayerMask gazeLayerMask;

    [Header("Label")]
    public GameObject labelPrefab;

    private Camera _cam;
    private GazeSelectable _currentSelectable;

    void Start()
    {
        _cam = Camera.main;
        if (_cam == null)
        {
            Debug.LogError("GazePersonSelector: No Main Camera found. Make sure your XR camera is tagged 'MainCamera'.");
        }
    }

    void Update()
    {
        if (_cam == null || labelPrefab == null) return;

        Ray ray = new Ray(_cam.transform.position, _cam.transform.forward);
        RaycastHit hit;

        GazeSelectable hitSelectable = null;

        if (Physics.Raycast(ray, out hit, maxDistance, gazeLayerMask.value))
        {
            hitSelectable = hit.collider.GetComponentInParent<GazeSelectable>();
        }

        if (hitSelectable != null)
        {
            if (hitSelectable != _currentSelectable)
            {
                HideCurrentLabel();
                _currentSelectable = hitSelectable;
                ShowLabelForSelectable(_currentSelectable);
            }
        }
        else
        {
            if (_currentSelectable != null)
            {
                HideCurrentLabel();
                _currentSelectable = null;
            }
        }
    }

    private void ShowLabelForSelectable(GazeSelectable selectable)
    {
        if (selectable == null) return;

        if (selectable.attachedLabel != null)
        {
            selectable.attachedLabel.gameObject.SetActive(true);
            return;
        }

        GameObject labelObj = Instantiate(labelPrefab);
        PersonLabel label = labelObj.GetComponent<PersonLabel>();

        if (label == null)
        {
            Debug.LogError("GazePersonSelector: labelPrefab has no PersonLabel component.");
            Destroy(labelObj);
            return;
        }

        label.target = selectable.transform;
        label.SetInfo(selectable.airQuality, selectable.heartRate);

        selectable.attachedLabel = label;
    }

    private void HideCurrentLabel()
    {
        if (_currentSelectable != null && _currentSelectable.attachedLabel != null)
        {
            _currentSelectable.attachedLabel.gameObject.SetActive(false);
        }
    }
}
