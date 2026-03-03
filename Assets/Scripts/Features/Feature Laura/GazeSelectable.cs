using UnityEngine;

public class GazeSelectable : MonoBehaviour
{
    [Header("Person Info")]
    [Tooltip("Air quality percentage")]
    public string airQuality = "75% Air";

    [Tooltip("Heart rate")]
    public string heartRate = "98 HR";

    [HideInInspector] public PersonLabel attachedLabel;
}
