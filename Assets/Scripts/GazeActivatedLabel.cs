using UnityEngine;

public class GazeActivatedLabel : MonoBehaviour
{
    [SerializeField] private GameObject labelObject;
    [SerializeField] private float maxGazeDistance = 10f;
    [SerializeField] private LayerMask targetLayer;
    
    private Camera mainCamera;
    private bool isLookingAt = false;

    void Start()
    {
        mainCamera = Camera.main;
        
        if (labelObject != null)
        {
            labelObject.SetActive(true);
        }
        
        Debug.Log("GazeActivatedLabel started. Camera found: " + (mainCamera != null));
        Debug.Log("Label object assigned: " + (labelObject != null));
    }

    void Update()
    {
        if (mainCamera == null) return;

        bool wasLookingAt = isLookingAt;
        isLookingAt = CheckGaze();

        if (isLookingAt != wasLookingAt)
        {
            if (labelObject != null)
            {
                labelObject.SetActive(isLookingAt);
                Debug.Log("Label visibility changed: " + isLookingAt);
            }
        }

        if (isLookingAt && labelObject != null)
        {
            labelObject.transform.LookAt(mainCamera.transform);
            labelObject.transform.Rotate(0, 180, 0);
        }
    }

    bool CheckGaze()
    {
        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        
        if (Physics.Raycast(ray, out RaycastHit hit, maxGazeDistance, targetLayer))
        {
            if (hit.collider.gameObject == gameObject)
            {
                return true;
            }
        }
        
        return false;
    }
}
