using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PersonLabelManager : MonoBehaviour
{
    public static PersonLabelManager Instance { get; private set; }
    
    [Header("Label Prefab")]
    public GameObject labelPrefab;
    
    [Header("Settings")]
    public float fadeInDuration = 0.2f;
    public float fadeOutDuration = 0.15f;
    public float labelDistance = 0.5f;
    public float labelScale = 0.002f;
    
    private Camera mainCamera;
    private Canvas labelCanvas;
    private GameObject currentLabel;
    private TextMeshProUGUI currentLabelText;
    private CanvasGroup currentLabelCanvasGroup;
    private PersonData currentPerson;
    private float fadeTimer = 0f;
    private bool isFading = false;
    private bool isFadingIn = false;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        mainCamera = Camera.main;
        SetupCanvas();
    }
    
    private void SetupCanvas()
    {
        labelCanvas = GetComponent<Canvas>();
        if (labelCanvas == null)
        {
            labelCanvas = gameObject.AddComponent<Canvas>();
        }
        
        labelCanvas.renderMode = RenderMode.WorldSpace;
        
        RectTransform canvasRect = labelCanvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(400, 100);
        canvasRect.localScale = Vector3.one * labelScale;
        
        if (GetComponent<CanvasScaler>() == null)
        {
            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 100;
        }
        
        if (GetComponent<GraphicRaycaster>() == null)
        {
            gameObject.AddComponent<GraphicRaycaster>();
        }
    }
    
    public void ShowLabel(PersonData person)
    {
        currentPerson = person;
        
        if (currentLabel == null)
        {
            CreateLabel();
        }
        
        currentLabelText.text = person.personName;
        currentLabel.SetActive(true);
        
        isFading = true;
        isFadingIn = true;
        fadeTimer = 0f;
    }
    
    public void HideLabel(PersonData person)
    {
        if (currentPerson == person && currentLabel != null)
        {
            isFading = true;
            isFadingIn = false;
            fadeTimer = 0f;
        }
    }
    
    private void CreateLabel()
    {
        if (labelPrefab != null)
        {
            currentLabel = Instantiate(labelPrefab, transform);
            currentLabelText = currentLabel.GetComponentInChildren<TextMeshProUGUI>();
            currentLabelCanvasGroup = currentLabel.GetComponent<CanvasGroup>();
            
            if (currentLabelCanvasGroup == null)
            {
                currentLabelCanvasGroup = currentLabel.AddComponent<CanvasGroup>();
            }
        }
        else
        {
            CreateDefaultLabel();
        }
        
        currentLabelCanvasGroup.alpha = 0f;
    }
    
    private void CreateDefaultLabel()
    {
        currentLabel = new GameObject("PersonLabel");
        currentLabel.transform.SetParent(transform, false);
        
        RectTransform labelRect = currentLabel.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0.5f, 0.5f);
        labelRect.anchorMax = new Vector2(0.5f, 0.5f);
        labelRect.sizeDelta = new Vector2(400, 100);
        
        currentLabelCanvasGroup = currentLabel.AddComponent<CanvasGroup>();
        
        GameObject background = new GameObject("Background");
        background.transform.SetParent(currentLabel.transform, false);
        Image bgImage = background.AddComponent<Image>();
        bgImage.color = new Color(0, 0, 0, 0.8f);
        
        RectTransform bgRect = background.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(background.transform, false);
        currentLabelText = textObj.AddComponent<TextMeshProUGUI>();
        currentLabelText.fontSize = 48;
        currentLabelText.color = Color.white;
        currentLabelText.alignment = TextAlignmentOptions.Center;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = new Vector2(-20, -20);
    }
    
    private void Update()
    {
        if (currentLabel != null && currentLabel.activeSelf && currentPerson != null)
        {
            UpdateLabelPosition();
        }
        
        if (isFading)
        {
            UpdateFade();
        }
    }
    
    private void UpdateLabelPosition()
    {
        Vector3 worldPos = currentPerson.GetLabelWorldPosition();
        
        transform.position = worldPos;
        
        if (mainCamera != null)
        {
            transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward, mainCamera.transform.rotation * Vector3.up);
        }
    }
    
    private void UpdateFade()
    {
        float duration = isFadingIn ? fadeInDuration : fadeOutDuration;
        fadeTimer += Time.deltaTime;
        
        float t = Mathf.Clamp01(fadeTimer / duration);
        currentLabelCanvasGroup.alpha = isFadingIn ? t : 1f - t;
        
        if (fadeTimer >= duration)
        {
            isFading = false;
            if (!isFadingIn && currentLabel != null)
            {
                currentLabel.SetActive(false);
                currentPerson = null;
            }
        }
    }
}
