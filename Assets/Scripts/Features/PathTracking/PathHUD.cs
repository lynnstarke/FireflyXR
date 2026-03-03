using UnityEngine;
using TMPro;
using System;

namespace PathTracking
{
    public class PathHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PathTracker pathTracker;
        [SerializeField] private Transform cameraTransform;

        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI distanceText;
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private TextMeshProUGUI pathBackText;

        [Header("Settings")]
        [SerializeField] private float updateInterval = 0.5f;
        [SerializeField] private bool showMetricUnits = true;

        private float startTime;
        private float lastUpdateTime;
        private Vector3 startPosition;

        private void Start()
        {
            if (pathTracker == null)
            {
                pathTracker = FindFirstObjectByType<PathTracker>();
            }

            if (cameraTransform == null)
            {
                cameraTransform = Camera.main.transform;
            }

            startTime = Time.time;
            startPosition = cameraTransform.position;
        }

        private void Update()
        {
            if (Time.time - lastUpdateTime >= updateInterval)
            {
                UpdateHUD();
                lastUpdateTime = Time.time;
            }
        }

        private void UpdateHUD()
        {
            UpdateDistanceDisplay();
            UpdateTimeDisplay();
            UpdatePathBackDisplay();
        }

        private void UpdateDistanceDisplay()
        {
            float totalDistance = CalculateTotalPathDistance();

            if (showMetricUnits)
            {
                distanceText.text = $"DISTANCE: {totalDistance:F1}m";
            }
            else
            {
                float feet = totalDistance * 3.28084f;
                distanceText.text = $"DISTANCE: {feet:F0}ft";
            }

            if (totalDistance > 40f)
            {
                distanceText.color = Color.red;
            }
            else if (totalDistance > 20f)
            {
                distanceText.color = Color.yellow;
            }
            else
            {
                distanceText.color = Color.green;
            }
        }

        private void UpdateTimeDisplay()
        {
            float elapsedSeconds = Time.time - startTime;
            TimeSpan timeSpan = TimeSpan.FromSeconds(elapsedSeconds);

            timeText.text = $"TIME: {timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";

            if (elapsedSeconds > 600)
            {
                timeText.color = Color.red;
            }
            else if (elapsedSeconds > 300)
            {
                timeText.color = Color.yellow;
            }
            else
            {
                timeText.color = Color.white;
            }
        }

        private void UpdatePathBackDisplay()
        {
            float distanceToStart = Vector3.Distance(cameraTransform.position, startPosition);

            if (showMetricUnits)
            {
                pathBackText.text = $"EXIT: {distanceToStart:F1}m";
            }
            else
            {
                float feet = distanceToStart * 3.28084f;
                pathBackText.text = $"EXIT: {feet:F0}ft";
            }

            if (distanceToStart > 40f)
            {
                pathBackText.color = Color.red;
            }
            else if (distanceToStart > 20f)
            {
                pathBackText.color = Color.yellow;
            }
            else
            {
                pathBackText.color = Color.green;
            }
        }

        private float CalculateTotalPathDistance()
        {
            if (pathTracker == null || pathTracker.Segments.Count == 0)
                return 0f;

            float totalDistance = 0f;

            foreach (var segment in pathTracker.Segments)
            {
                Vector3[] points = segment.GetPointsArray();

                for (int i = 1; i < points.Length; i++)
                {
                    totalDistance += Vector3.Distance(points[i - 1], points[i]);
                }
            }

            return totalDistance;
        }
    }
}
