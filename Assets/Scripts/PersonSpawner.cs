using UnityEngine;

public class PersonSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject personPrefab;
    public int numberOfPeople = 5;
    public float spawnDistance = 3f;
    public float spawnRadius = 2f;
    public float minDistanceBetweenPeople = 1.5f;
    
    [Header("Spawn Area")]
    public float horizontalAngleRange = 90f;
    public float verticalAngleRange = 40f;
    
    [Header("VR Camera Reference")]
    public Transform centerEyeAnchor;
    
    private Camera mainCamera;
    
    private void Start()
    {
        mainCamera = Camera.main;
        
        if (centerEyeAnchor == null && mainCamera != null)
        {
            centerEyeAnchor = mainCamera.transform;
        }
        
        SpawnPeople();
    }
    
    private void SpawnPeople()
    {
        if (personPrefab == null)
        {
            Debug.LogError("Person prefab is not assigned!");
            return;
        }
        
        if (centerEyeAnchor == null)
        {
            Debug.LogError("No center eye anchor found!");
            return;
        }
        
        for (int i = 0; i < numberOfPeople; i++)
        {
            Vector3 spawnPosition = GetRandomSpawnPosition();
            
            int attempts = 0;
            while (IsTooCloseToOthers(spawnPosition) && attempts < 20)
            {
                spawnPosition = GetRandomSpawnPosition();
                attempts++;
            }
            
            GameObject person = Instantiate(personPrefab, spawnPosition, Quaternion.identity);
            person.transform.LookAt(new Vector3(centerEyeAnchor.position.x, person.transform.position.y, centerEyeAnchor.position.z));
            person.name = $"Person_{i + 1}";
            
            PersonData personData = person.GetComponent<PersonData>();
            if (personData != null)
            {
                personData.personName = $"Person {i + 1}";
            }
        }
    }
    
    private Vector3 GetRandomSpawnPosition()
    {
        float horizontalAngle = Random.Range(-horizontalAngleRange / 2f, horizontalAngleRange / 2f);
        float verticalAngle = Random.Range(-verticalAngleRange / 2f, verticalAngleRange / 2f);
        
        Vector3 direction = Quaternion.Euler(verticalAngle, horizontalAngle, 0) * centerEyeAnchor.forward;
        
        float distance = spawnDistance + Random.Range(-spawnRadius / 2f, spawnRadius / 2f);
        
        Vector3 spawnPos = centerEyeAnchor.position + direction * distance;
        
        spawnPos.y = Mathf.Max(0.5f, spawnPos.y);
        
        return spawnPos;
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
