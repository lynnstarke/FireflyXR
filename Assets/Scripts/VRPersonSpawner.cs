using UnityEngine;

public class VRPersonSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject personPrefab;
    public int numberOfPeople = 1;
    public float spawnDistance = 2f;
    public float spawnRadius = 0.5f;
    public float minDistanceBetweenPeople = 1.5f;
    
    [Header("Spawn Area")]
    public float horizontalAngleRange = 120f;
    public float verticalAngleRange = 40f;
    public float minVerticalAngle = -20f;
    public float maxVerticalAngle = 20f;
    
    [Header("VR Camera")]
    public Camera vrCamera;
    
    [Header("Ground Settings")]
    public bool placeOnGround = true;
    public float groundHeight = 0f;
    
    private Transform centerEyeAnchor;
    
    private void Start()
    {
        if (vrCamera == null)
        {
            vrCamera = Camera.main;
        }
        
        if (vrCamera == null)
        {
            GameObject cameraRig = GameObject.Find("OVRCameraRig");
            if (cameraRig != null)
            {
                Transform centerEye = cameraRig.transform.Find("TrackingSpace/CenterEyeAnchor");
                if (centerEye != null)
                {
                    centerEyeAnchor = centerEye;
                    vrCamera = centerEye.GetComponent<Camera>();
                }
            }
        }
        
        Invoke(nameof(SpawnPeople), 0.5f);
    }
    
    private void SpawnPeople()
    {
        if (personPrefab == null)
        {
            Debug.LogError("Person prefab is not assigned!");
            return;
        }
        
        Transform cameraTransform = centerEyeAnchor != null ? centerEyeAnchor : vrCamera.transform;
        
        for (int i = 0; i < numberOfPeople; i++)
        {
            Vector3 spawnPosition = GetRandomSpawnPosition(cameraTransform);
            
            int attempts = 0;
            while (IsTooCloseToOthers(spawnPosition) && attempts < 30)
            {
                spawnPosition = GetRandomSpawnPosition(cameraTransform);
                attempts++;
            }
            
            GameObject person = Instantiate(personPrefab, spawnPosition, Quaternion.identity);
            
            Vector3 lookAtPosition = cameraTransform.position;
            lookAtPosition.y = person.transform.position.y;
            person.transform.LookAt(lookAtPosition);
            
            person.name = $"Person_{i + 1}";
            
            PersonData personData = person.GetComponent<PersonData>();
            if (personData != null)
            {
                personData.personName = $"Person {i + 1}";
            }
        }
    }
    
    private Vector3 GetRandomSpawnPosition(Transform cameraTransform)
    {
        float horizontalAngle = Random.Range(-horizontalAngleRange / 2f, horizontalAngleRange / 2f);
        float verticalAngle = Random.Range(minVerticalAngle, maxVerticalAngle);
        
        Vector3 forward = cameraTransform.forward;
        forward.y = 0;
        forward.Normalize();
        
        Quaternion rotation = Quaternion.Euler(0, horizontalAngle, 0);
        Vector3 direction = rotation * forward;
        
        float distance = spawnDistance + Random.Range(-spawnRadius, spawnRadius);
        
        Vector3 horizontalPosition = cameraTransform.position + direction * distance;
        
        if (placeOnGround)
        {
            horizontalPosition.y = groundHeight;
        }
        else
        {
            horizontalPosition.y = cameraTransform.position.y + Mathf.Tan(verticalAngle * Mathf.Deg2Rad) * distance;
        }
        
        return horizontalPosition;
    }
    
    private bool IsTooCloseToOthers(Vector3 position)
    {
        PersonData[] existingPeople = FindObjectsByType<PersonData>(FindObjectsSortMode.None);
        
        foreach (PersonData person in existingPeople)
        {
            if (Vector3.Distance(position, person.transform.position) < minDistanceBetweenPeople)
            {
                return true;
            }
        }
        
        return false;
    }
}
