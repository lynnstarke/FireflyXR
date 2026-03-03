using UnityEngine;
using System.Collections.Generic;

namespace PathTracking
{
    public class PathAnchorManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PathTracker pathTracker;

        [Header("Anchor Settings")]
        [SerializeField] private float anchorInterval = 10f;
        [SerializeField] private bool enableAnchors = true;

        private List<AnchorPoint> anchorPoints = new List<AnchorPoint>();
        private float distanceSinceLastAnchor;
        private Vector3 lastAnchorPosition;

        private class AnchorPoint
        {
            public Vector3 position;
            public int segmentIndex;
            public int pointIndex;
            public float timestamp;

            public AnchorPoint(Vector3 pos, int segIdx, int ptIdx)
            {
                position = pos;
                segmentIndex = segIdx;
                pointIndex = ptIdx;
                timestamp = Time.time;
            }
        }

        private void Start()
        {
            if (pathTracker == null)
            {
                pathTracker = GetComponent<PathTracker>();
            }

            if (enableAnchors && pathTracker != null)
            {
                pathTracker.OnPointAdded += OnPointAdded;
                lastAnchorPosition = pathTracker.transform.position;
            }
        }

        private void OnDestroy()
        {
            if (pathTracker != null)
            {
                pathTracker.OnPointAdded -= OnPointAdded;
            }
        }

        private void OnPointAdded(Vector3 point)
        {
            distanceSinceLastAnchor += Vector3.Distance(lastAnchorPosition, point);
            lastAnchorPosition = point;

            if (distanceSinceLastAnchor >= anchorInterval)
            {
                CreateAnchor(point);
                distanceSinceLastAnchor = 0f;
            }
        }

        private void CreateAnchor(Vector3 position)
        {
            int segmentIndex = pathTracker.Segments.Count - 1;
            int pointIndex = pathTracker.Segments[segmentIndex].PointCount - 1;

            AnchorPoint anchor = new AnchorPoint(position, segmentIndex, pointIndex);
            anchorPoints.Add(anchor);

            Debug.Log($"Created anchor at {position}, Total anchors: {anchorPoints.Count}");
        }
    }
}
