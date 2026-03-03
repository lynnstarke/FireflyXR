using UnityEngine;
using System.Collections.Generic;

namespace PathTracking
{
    public class PathSegment
    {
        private List<Vector3> points;
        private int segmentIndex;
        private float creationTime;

        public List<Vector3> Points => points;
        public int PointCount => points.Count;
        public int SegmentIndex => segmentIndex;
        public float CreationTime => creationTime;

        public PathSegment(int index)
        {
            segmentIndex = index;
            points = new List<Vector3>();
            creationTime = Time.time;
        }

        public void AddPoint(Vector3 point)
        {
            points.Add(point);
        }

        public void RemovePoints(int startIndex, int count)
        {
            if (startIndex < 0 || startIndex >= points.Count) return;

            int actualCount = Mathf.Min(count, points.Count - startIndex);
            points.RemoveRange(startIndex, actualCount);
        }

        public void Clear()
        {
            points.Clear();
        }

        public Vector3[] GetPointsArray()
        {
            return points.ToArray();
        }
    }
}
