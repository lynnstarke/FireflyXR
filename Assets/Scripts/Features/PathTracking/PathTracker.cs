using UnityEngine;
using System.Collections.Generic;
using System;

namespace PathTracking
{
    public class PathTracker : MonoBehaviour
    {
        [Header("Tracking Settings")]
        [SerializeField] private Transform trackedTransform;
        [SerializeField] private float minDistanceThreshold = 0.1f;
        [SerializeField] private float recordingInterval = 0.05f;
        [SerializeField] private int maxTotalPoints = 5000;
        [SerializeField] private float heightOffset = -1.6f;

        [Header("Segmentation")]
        [SerializeField] private int pointsPerSegment = 150;

        public event Action<Vector3> OnPointAdded;
        public event Action<PathSegment> OnSegmentCompleted;

        private List<PathSegment> segments = new List<PathSegment>();
        private PathSegment currentSegment;
        private Vector3 lastRecordedPosition;
        private float timeSinceLastRecord;
        private int totalPointCount;
        private bool isTracking;

        public List<PathSegment> Segments => segments;
        public bool IsTracking => isTracking;
        public int TotalPointCount => totalPointCount;

        private void Start()
        {
            if (trackedTransform == null)
            {
                trackedTransform = Camera.main.transform;
            }

            CreateNewSegment();
            StartTracking();
        }

        private void Update()
        {
            if (!isTracking) return;

            timeSinceLastRecord += Time.deltaTime;

            if (timeSinceLastRecord >= recordingInterval)
            {
                TryRecordPoint();
                timeSinceLastRecord = 0f;
            }
        }

        private void TryRecordPoint()
        {
            Vector3 currentPosition = trackedTransform.position;

            if (Vector3.Distance(currentPosition, lastRecordedPosition) >= minDistanceThreshold)
            {
                RecordPoint(currentPosition);
            }
        }

        private void RecordPoint(Vector3 position)
        {
            position.y += heightOffset;

            if (totalPointCount >= maxTotalPoints)
            {
                RemoveOldestPoints(100);
            }

            currentSegment.AddPoint(position);
            lastRecordedPosition = position;
            totalPointCount++;

            OnPointAdded?.Invoke(position);

            if (currentSegment.PointCount >= pointsPerSegment)
            {
                CompleteCurrentSegment();
            }
        }

        private void CompleteCurrentSegment()
        {
            OnSegmentCompleted?.Invoke(currentSegment);
            CreateNewSegment();
        }

        private void CreateNewSegment()
        {
            currentSegment = new PathSegment(segments.Count);
            segments.Add(currentSegment);

            if (lastRecordedPosition != Vector3.zero)
            {
                currentSegment.AddPoint(lastRecordedPosition);
            }
        }

        private void RemoveOldestPoints(int count)
        {
            int pointsToRemove = count;

            for (int i = 0; i < segments.Count && pointsToRemove > 0; i++)
            {
                PathSegment segment = segments[i];
                int pointsInSegment = segment.PointCount;

                if (pointsInSegment <= pointsToRemove)
                {
                    pointsToRemove -= pointsInSegment;
                    totalPointCount -= pointsInSegment;
                    segment.Clear();
                }
                else
                {
                    segment.RemovePoints(0, pointsToRemove);
                    totalPointCount -= pointsToRemove;
                    pointsToRemove = 0;
                }
            }

            segments.RemoveAll(s => s.PointCount == 0);
        }

        private void StartTracking()
        {
            isTracking = true;
            lastRecordedPosition = trackedTransform.position;
            lastRecordedPosition.y += heightOffset;
        }
    }
}
