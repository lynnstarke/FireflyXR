using UnityEngine;
using System.Collections.Generic;

namespace PathTracking
{
    public class PathVisualizer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PathTracker pathTracker;
        [SerializeField] private Material pathMaterial;

        [Header("Visualization Settings")]
        [SerializeField] private float lineWidth = 0.15f;
        [SerializeField] private bool useWorldSpace = true;

        [Header("Gradient Colors")]
        [SerializeField] private Color recentPathColor = new Color(1f, 0.8f, 0f, 1f);
        [SerializeField] private Color oldPathColor = new Color(1f, 0.8f, 0f, 0.3f);

        [Header("Performance")]
        [SerializeField] private float cullingDistance = 50f;
        [SerializeField] private bool enableCulling = true;

        private Dictionary<PathSegment, LineRenderer> segmentRenderers = new Dictionary<PathSegment, LineRenderer>();
        private Transform cameraTransform;

        private void Start()
        {
            if (pathTracker == null)
            {
                pathTracker = GetComponent<PathTracker>();
            }

            cameraTransform = Camera.main.transform;

            pathTracker.OnSegmentCompleted += OnSegmentCompleted;
        }

        private void OnDestroy()
        {
            if (pathTracker != null)
            {
                pathTracker.OnSegmentCompleted -= OnSegmentCompleted;
            }
        }

        private void Update()
        {
            if (enableCulling)
            {
                UpdateCulling();
            }

            UpdateCurrentSegment();
        }

        private void OnSegmentCompleted(PathSegment segment)
        {
            CreateLineRendererForSegment(segment);
        }

        private void UpdateCurrentSegment()
        {
            if (pathTracker.Segments.Count == 0) return;

            PathSegment currentSegment = pathTracker.Segments[pathTracker.Segments.Count - 1];

            if (!segmentRenderers.ContainsKey(currentSegment))
            {
                CreateLineRendererForSegment(currentSegment);
            }

            LineRenderer lineRenderer = segmentRenderers[currentSegment];
            UpdateLineRenderer(lineRenderer, currentSegment);
        }

        private void CreateLineRendererForSegment(PathSegment segment)
        {
            GameObject segmentObject = new GameObject($"PathSegment_{segment.SegmentIndex}");
            segmentObject.transform.SetParent(transform);
            segmentObject.transform.localPosition = Vector3.zero;
            segmentObject.transform.localRotation = Quaternion.identity;

            LineRenderer lineRenderer = segmentObject.AddComponent<LineRenderer>();
            ConfigureLineRenderer(lineRenderer);

            segmentRenderers[segment] = lineRenderer;
            UpdateLineRenderer(lineRenderer, segment);
        }

        private void ConfigureLineRenderer(LineRenderer lineRenderer)
        {
            lineRenderer.material = pathMaterial;
            lineRenderer.startWidth = lineWidth;
            lineRenderer.endWidth = lineWidth;
            lineRenderer.useWorldSpace = useWorldSpace;
            lineRenderer.numCapVertices = 10;
            lineRenderer.numCornerVertices = 10;
            lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lineRenderer.receiveShadows = false;
            lineRenderer.alignment = LineAlignment.View;
            lineRenderer.textureMode = LineTextureMode.Stretch;
            lineRenderer.generateLightingData = false;

            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(oldPathColor, 0f),
                    new GradientColorKey(recentPathColor, 1f)
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(oldPathColor.a, 0f),
                    new GradientAlphaKey(recentPathColor.a, 1f)
                }
            );
            lineRenderer.colorGradient = gradient;
        }

        private void UpdateLineRenderer(LineRenderer lineRenderer, PathSegment segment)
        {
            if (segment.PointCount < 2)
            {
                lineRenderer.positionCount = 0;
                return;
            }

            Vector3[] points = segment.GetPointsArray();
            lineRenderer.positionCount = points.Length;
            lineRenderer.SetPositions(points);
        }

        private void UpdateCulling()
        {
            if (cameraTransform == null) return;

            Vector3 cameraPosition = cameraTransform.position;

            foreach (var kvp in segmentRenderers)
            {
                PathSegment segment = kvp.Key;
                LineRenderer lineRenderer = kvp.Value;

                if (segment.PointCount == 0)
                {
                    lineRenderer.enabled = false;
                    continue;
                }

                float distanceToSegment = GetDistanceToSegment(cameraPosition, segment);
                lineRenderer.enabled = distanceToSegment <= cullingDistance;
            }
        }

        private float GetDistanceToSegment(Vector3 position, PathSegment segment)
        {
            if (segment.PointCount == 0) return float.MaxValue;

            float minDistance = float.MaxValue;
            Vector3[] points = segment.GetPointsArray();

            foreach (Vector3 point in points)
            {
                float distance = Vector3.Distance(position, point);
                if (distance < minDistance)
                {
                    minDistance = distance;
                }
            }

            return minDistance;
        }

        public void ClearVisualization()
        {
            foreach (var kvp in segmentRenderers)
            {
                if (kvp.Value != null && kvp.Value.gameObject != null)
                {
                    Destroy(kvp.Value.gameObject);
                }
            }
            segmentRenderers.Clear();
        }
    }
}
