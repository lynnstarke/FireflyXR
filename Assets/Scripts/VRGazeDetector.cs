using UnityEngine;

public class VRGazeDetector : MonoBehaviour
{
    [Header("Raycast Settings")]
    public float maxRaycastDistance = 10f;
    public LayerMask personLayerMask = ~0;
    public float raycastInterval = 0.1f;
    
    [Header("Gaze Settings")]
    public float gazeActivationTime = 0.5f;
    
    [Header("VR Camera Reference")]
    public Transform centerEyeAnchor;
    
    private PersonData currentLookedAtPerson;
    private PersonData potentialPerson;
    private float gazeTimer = 0f;
    private float raycastTimer = 0f;
    
    private void Start()
    {
        if (centerEyeAnchor == null)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                centerEyeAnchor = mainCamera.transform;
            }
            else
            {
                Debug.LogError("VRGazeDetector: No center eye anchor or main camera found!");
            }
        }
    }
    
    private void Update()
    {
        if (centerEyeAnchor == null)
            return;
            
        raycastTimer += Time.deltaTime;
        
        if (raycastTimer >= raycastInterval)
        {
            raycastTimer = 0f;
            PerformGazeDetection();
        }
    }
    
    private void PerformGazeDetection()
    {
        Ray ray = new Ray(centerEyeAnchor.position, centerEyeAnchor.forward);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, maxRaycastDistance, personLayerMask))
        {
            PersonData person = hit.collider.GetComponent<PersonData>();
            
            if (person != null)
            {
                if (potentialPerson == person)
                {
                    gazeTimer += raycastInterval;
                    
                    if (gazeTimer >= gazeActivationTime && currentLookedAtPerson != person)
                    {
                        SetLookedAtPerson(person);
                    }
                }
                else
                {
                    potentialPerson = person;
                    gazeTimer = 0f;
                }
                
                return;
            }
        }
        
        potentialPerson = null;
        gazeTimer = 0f;
        SetLookedAtPerson(null);
    }
    
    private void SetLookedAtPerson(PersonData person)
    {
        if (currentLookedAtPerson != null)
        {
            currentLookedAtPerson.IsBeingLookedAt = false;
        }
        
        currentLookedAtPerson = person;
        
        if (currentLookedAtPerson != null)
        {
            currentLookedAtPerson.IsBeingLookedAt = true;
        }
    }
}
