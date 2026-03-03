using System.Collections.Generic;
using UnityEngine;
using Meta.XR.MRUtilityKit;

public class MRUKObstacleHighlighter : MonoBehaviour
{
    [Header("MRUK References")]
    [SerializeField] private MRUK mrukInstance;
    
    [Header("Highlight Settings")]
    [SerializeField] private bool highlightWalls = true;
    [SerializeField] private bool highlightFurniture = true;
    [SerializeField] private Color closeRangeColor = new Color(1f, 0.3f, 0f, 0.8f);
    [SerializeField] private Color mediumRangeColor = new Color(1f, 1f, 0f, 0.6f);
    [SerializeField] private float closeRange = 2f;
    [SerializeField] private float mediumRange = 5f;
    
    [Header("Player Reference")]
    [SerializeField] private Transform playerHead;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;
    
    private Dictionary<MRUKAnchor, Renderer[]> highlightedObjects = new Dictionary<MRUKAnchor, Renderer[]>();
    private EffectMesh effectMesh;
    private bool isInitialized = false;
    
    private void Awake()
    {
        if (mrukInstance == null)
        {
            mrukInstance = FindFirstObjectByType<MRUK>();
            if (mrukInstance != null && showDebugLogs)
                Debug.Log("[MRUKObstacleHighlighter] ✅ MRUK automatisch gefunden");
            else
                Debug.LogError("[MRUKObstacleHighlighter] ❌ MRUK nicht gefunden!");
        }
        
        if (playerHead == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                playerHead = mainCam.transform;
                if (showDebugLogs)
                    Debug.Log($"[MRUKObstacleHighlighter] ✅ PlayerHead gefunden: {playerHead.name}");
            }
            else
            {
                Debug.LogWarning("[MRUKObstacleHighlighter] ⚠️ Keine MainCamera gefunden!");
            }
        }
        
        effectMesh = FindFirstObjectByType<EffectMesh>();
        if (effectMesh != null && showDebugLogs)
            Debug.Log("[MRUKObstacleHighlighter] ✅ EffectMesh gefunden");
    }
    
    private void Start()
    {
        if (mrukInstance != null)
        {
            mrukInstance.RegisterSceneLoadedCallback(OnSceneLoaded);
            if (showDebugLogs)
                Debug.Log("[MRUKObstacleHighlighter] 🔔 Callback registriert, warte auf Raum-Daten...");
        }
        else
        {
            Debug.LogError("[MRUKObstacleHighlighter] ❌ Kann nicht starten - MRUK fehlt!");
        }
        
        Invoke(nameof(TryManualSetup), 2f);
    }
    
    private void TryManualSetup()
    {
        if (!isInitialized && MRUK.Instance != null)
        {
            if (showDebugLogs)
                Debug.Log("[MRUKObstacleHighlighter] 🔄 Versuche manuelle Initialisierung...");
            SetupRoomHighlights();
        }
    }
    
    private void OnSceneLoaded()
    {
        if (showDebugLogs)
            Debug.Log("[MRUKObstacleHighlighter] 🎬 OnSceneLoaded Callback ausgelöst!");
        SetupRoomHighlights();
    }
    
    private void SetupRoomHighlights()
    {
        MRUKRoom currentRoom = MRUK.Instance?.GetCurrentRoom();
        if (currentRoom == null)
        {
            Debug.LogWarning("[MRUKObstacleHighlighter] ⚠️ Kein Raum gefunden! Läuft die App auf dem Quest?");
            return;
        }
        
        List<MRUKAnchor> anchors = currentRoom.Anchors;
        if (showDebugLogs)
            Debug.Log($"[MRUKObstacleHighlighter] 🏠 {anchors.Count} Anchors im Raum gefunden");
        
        int preparedCount = 0;
        foreach (MRUKAnchor anchor in anchors)
        {
            if (ShouldHighlightAnchor(anchor))
            {
                PrepareAnchorForHighlighting(anchor);
                preparedCount++;
            }
        }
        
        if (showDebugLogs)
            Debug.Log($"[MRUKObstacleHighlighter] ✅ {preparedCount} Objekte für Highlighting vorbereitet");
        
        isInitialized = true;
    }
    
    private bool ShouldHighlightAnchor(MRUKAnchor anchor)
    {
        if (!highlightWalls && anchor.HasAnyLabel(MRUKAnchor.SceneLabels.WALL_FACE))
            return false;
            
        if (!highlightFurniture && anchor.HasAnyLabel(
            MRUKAnchor.SceneLabels.TABLE | 
            MRUKAnchor.SceneLabels.COUCH | 
            MRUKAnchor.SceneLabels.OTHER))
            return false;
            
        return true;
    }
    
    private void PrepareAnchorForHighlighting(MRUKAnchor anchor)
    {
        Renderer[] renderers = anchor.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            highlightedObjects[anchor] = renderers;
            
            foreach (Renderer renderer in renderers)
            {
                if (renderer.material != null && renderer.material.HasProperty("_EmissionColor"))
                {
                    renderer.material.EnableKeyword("_EMISSION");
                }
            }
            
            if (showDebugLogs)
                Debug.Log($"[MRUKObstacleHighlighter] 📦 Anchor '{anchor.name}' mit {renderers.Length} Renderer(n) vorbereitet");
        }
    }
    
    private void Update()
    {
        if (playerHead == null)
        {
            return;
        }
        
        if (highlightedObjects.Count == 0)
        {
            return;
        }
            
        UpdateObjectHighlights();
    }
    
    private void UpdateObjectHighlights()
    {
        foreach (var kvp in highlightedObjects)
        {
            MRUKAnchor anchor = kvp.Key;
            if (anchor == null) continue;
            
            Renderer[] renderers = kvp.Value;
            
            float distance = Vector3.Distance(playerHead.position, anchor.transform.position);
            
            Color targetColor = Color.clear;
            if (distance <= closeRange)
            {
                targetColor = closeRangeColor;
            }
            else if (distance <= mediumRange)
            {
                targetColor = mediumRangeColor;
            }
            
            foreach (Renderer renderer in renderers)
            {
                if (renderer != null)
                {
                    ApplyHighlightToRenderer(renderer, targetColor);
                }
            }
        }
    }
    
    private void ApplyHighlightToRenderer(Renderer renderer, Color color)
    {
        if (renderer.material.HasProperty("_EmissionColor"))
        {
            renderer.material.SetColor("_EmissionColor", color);
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        if (playerHead == null) return;
        
        Gizmos.color = closeRangeColor;
        Gizmos.DrawWireSphere(playerHead.position, closeRange);
        
        Gizmos.color = mediumRangeColor;
        Gizmos.DrawWireSphere(playerHead.position, mediumRange);
    }
}
