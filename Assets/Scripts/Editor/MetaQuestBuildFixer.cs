using UnityEditor;
using UnityEngine;

public class MetaQuestBuildFixer : MonoBehaviour
{
    [MenuItem("Tools/Fix Meta Quest Build Settings")]
    public static void FixBuildSettings()
    {
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;
        
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.GameActivity;
        
        if (PlayerSettings.Android.targetSdkVersion < AndroidSdkVersions.AndroidApiLevel32)
        {
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        }
        
        Debug.Log("Meta Quest build settings fixed!");
        Debug.Log("- Minimum API Level set to 32");
        Debug.Log("- Application Entry set to GameActivity");
        Debug.Log("Please install OpenXR and XR Plugin Management if not already installed.");
    }
}
