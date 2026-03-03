using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

public class SceneSwitcher : MonoBehaviour
{
    [Header("Scenes to Switch Between")]
    [SerializeField] private string[] sceneNames = new string[]
    {
        "PathTracking",
        "Laura Feature",
        "Feature Suhal"
    };

    private int currentSceneIndex = 0;
    private static SceneSwitcher instance;
    private float lastSwitchTime = 0f;
    private const float SWITCH_COOLDOWN = 1f;
    private InputDevice rightController;
    private bool wasButtonPressed = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log("⚠️ Duplicate SceneSwitcher - destroying!");
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("✅ SceneSwitcher INITIALIZED!");
    }

    private void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        for (int i = 0; i < sceneNames.Length; i++)
        {
            if (sceneNames[i] == currentScene)
            {
                currentSceneIndex = i;
                break;
            }
        }

        Debug.Log($"📍 SCENE: {sceneNames[currentSceneIndex]}");
        Debug.Log($"🎮 READY: Press B or A button on right controller!");
    }

    private void Update()
    {
        if (Time.time - lastSwitchTime < SWITCH_COOLDOWN)
            return;

        if (!rightController.isValid)
        {
            rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            if (rightController.isValid)
            {
                Debug.Log($"🎮 RIGHT CONTROLLER FOUND: {rightController.name}");
            }
            return;
        }

        bool bButton = false;
        bool aButton = false;

        rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out bButton);
        rightController.TryGetFeatureValue(CommonUsages.primaryButton, out aButton);

        bool currentlyPressed = bButton || aButton;

        if (currentlyPressed && !wasButtonPressed)
        {
            wasButtonPressed = true;
            string buttonName = bButton ? "B" : "A";
            Debug.Log($"🎮 {buttonName} BUTTON PRESSED!");
            lastSwitchTime = Time.time;
            LoadNextScene();
        }
        else if (!currentlyPressed)
        {
            wasButtonPressed = false;
        }

        if (Time.frameCount % 300 == 0)
        {
            Debug.Log($"👁️ HEARTBEAT: Controller={rightController.name}, B={bButton}, A={aButton}");
        }
    }

    public void LoadNextScene()
    {
        currentSceneIndex++;
        if (currentSceneIndex >= sceneNames.Length)
            currentSceneIndex = 0;

        string sceneName = sceneNames[currentSceneIndex];
        Debug.Log($"🔄 >>> SWITCHING TO: {sceneName} <<<");
        SceneManager.LoadScene(sceneName);
    }
}
