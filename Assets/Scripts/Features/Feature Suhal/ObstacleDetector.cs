using System.Collections.Generic;
using UnityEngine;

public class ObstacleDetector : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private Transform playerHead;
    [SerializeField] private float closeRange = 2f;
    [SerializeField] private float mediumRange = 5f;
    [SerializeField] private float scanInterval = 0.1f;
    [SerializeField] private int raysPerScan = 32;

    [Header("Highlight Settings")]
    [SerializeField] private Color closeRangeColor = new Color(1f, 0.3f, 0f, 0.8f);
    [SerializeField] private Color mediumRangeColor = new Color(1f, 1f, 0f, 0.6f);
    [SerializeField] private float highlightDuration = 0.5f;

    [Header("Layers")]
    [SerializeField] private LayerMask detectionLayers = ~0;

    private List<ObstacleHighlight> activeHighlights = new List<ObstacleHighlight>();
    private float scanTimer = 0f;

    private void Awake()
    {
        if (playerHead == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                playerHead = mainCam.transform;
                Debug.Log($"[ObstacleDetector] Auto-gefunden: MainCamera als playerHead");
            }
            else
            {
                Debug.LogError("[ObstacleDetector] Keine MainCamera gefunden!");
            }
        }
    }

    private void Update()
    {
        if (playerHead == null)
        {
            Debug.LogWarning("[ObstacleDetector] playerHead ist NULL! Kann nicht scannen.");
            return;
        }

        scanTimer += Time.deltaTime;
        if (scanTimer >= scanInterval)
        {
            scanTimer = 0f;
            ScanForObstacles();
        }

        UpdateHighlights();
    }

    private void ScanForObstacles()
    {
        Vector3 origin = playerHead.position;
        int hitCount = 0;

        for (int i = 0; i < raysPerScan; i++)
        {
            float theta = (i / (float)raysPerScan) * Mathf.PI * 2f;
            float phi = Mathf.Acos(1f - 2f * (i / (float)raysPerScan));
            
            Vector3 direction = new Vector3(
                Mathf.Sin(phi) * Mathf.Cos(theta),
                Mathf.Sin(phi) * Mathf.Sin(theta),
                Mathf.Cos(phi)
            );

            if (Physics.Raycast(origin, direction, out RaycastHit hit, mediumRange, detectionLayers))
            {
                hitCount++;
                float distance = hit.distance;
                Color highlightColor = distance <= closeRange ? closeRangeColor : mediumRangeColor;
                
                AddOrUpdateHighlight(hit.point, hit.normal, highlightColor, distance);
            }
        }
        
        if (hitCount > 0)
        {
            Debug.Log($"[ObstacleDetector] 🎯 {hitCount} Hindernisse gefunden! Aktive Highlights: {activeHighlights.Count}");
        }
    }

    private void AddOrUpdateHighlight(Vector3 position, Vector3 normal, Color color, float distance)
    {
        ObstacleHighlight existing = activeHighlights.Find(h => Vector3.Distance(h.position, position) < 0.5f);
        
        if (existing != null)
        {
            existing.RefreshLifetime(highlightDuration);
            existing.color = color;
        }
        else
        {
            GameObject highlightObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            highlightObj.name = "ObstacleHighlight";
            highlightObj.transform.position = position;
            highlightObj.transform.localScale = Vector3.one * Mathf.Lerp(0.5f, 0.25f, distance / mediumRange);
            
            Destroy(highlightObj.GetComponent<Collider>());
            
            Renderer renderer = highlightObj.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Surface", 1);
            mat.SetFloat("_Blend", 0);
            renderer.material = mat;

            ObstacleHighlight highlight = highlightObj.AddComponent<ObstacleHighlight>();
            highlight.Initialize(position, color, highlightDuration);
            activeHighlights.Add(highlight);
        }
    }

    private void UpdateHighlights()
    {
        for (int i = activeHighlights.Count - 1; i >= 0; i--)
        {
            if (activeHighlights[i] == null || activeHighlights[i].IsExpired())
            {
                if (activeHighlights[i] != null && activeHighlights[i].gameObject != null)
                    Destroy(activeHighlights[i].gameObject);
                
                activeHighlights.RemoveAt(i);
            }
        }
    }

    private void OnDisable()
    {
        foreach (var highlight in activeHighlights)
        {
            if (highlight != null && highlight.gameObject != null)
                Destroy(highlight.gameObject);
        }
        activeHighlights.Clear();
    }

    private void OnDrawGizmosSelected()
    {
        if (playerHead == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(playerHead.position, closeRange);
        
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(playerHead.position, mediumRange);
    }
}

public class ObstacleHighlight : MonoBehaviour
{
    public Vector3 position;
    public Color color;
    private float lifetime;
    private float currentLife;

    public void Initialize(Vector3 pos, Color col, float life)
    {
        position = pos;
        color = col;
        lifetime = life;
        currentLife = life;
    }

    public void RefreshLifetime(float newLifetime)
    {
        lifetime = newLifetime;
        currentLife = newLifetime;
    }

    public bool IsExpired()
    {
        currentLife -= Time.deltaTime;
        return currentLife <= 0f;
    }

    private void Update()
    {
        if (currentLife > 0f)
        {
            float alpha = Mathf.Clamp01(currentLife / lifetime);
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null && renderer.material != null)
            {
                Color newColor = color;
                newColor.a *= alpha;
                renderer.material.SetColor("_BaseColor", newColor);
            }
        }
    }
}