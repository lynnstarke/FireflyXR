using UnityEngine;

namespace PathTracking
{
    public class PathSystemController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private PathTracker pathTracker;
        [SerializeField] private PathVisualizer pathVisualizer;
        [SerializeField] private PathAnchorManager anchorManager;

        private void Start()
        {
            if (pathTracker == null)
                pathTracker = GetComponent<PathTracker>();

            if (pathVisualizer == null)
                pathVisualizer = GetComponent<PathVisualizer>();

            if (anchorManager == null)
                anchorManager = GetComponent<PathAnchorManager>();
        }
    }
}
