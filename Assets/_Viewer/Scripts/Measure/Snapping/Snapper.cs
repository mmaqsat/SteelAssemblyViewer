using System;
using System.Collections.Generic;
using UnityEngine;

namespace Viewer.Measure.Snapping
{
    /// <summary>
    /// Turns a screen position into a measurable point: a visible corner near the cursor,
    /// else a visible edge, else the surface under the cursor. Distances are in screen pixels,
    /// so snapping feels the same at every zoom level.
    /// </summary>
    public sealed class Snapper
    {
        private const float ReferenceScreenHeight = 1620f;  // the designs' height; radius scales with it
        private const float MinOcclusionTolerance = 0.002f; // 2 mm
        private const float BehindSurfaceSlack = 0.05f;     // ignore features > 5 cm behind the surface hit

        private struct Candidate
        {
            public float ScreenDistance;
            public Vector3 World;
        }

        private static readonly Comparison<Candidate> ByScreenDistance =
            (x, y) => x.ScreenDistance.CompareTo(y.ScreenDistance);

        private readonly Camera _camera;
        private readonly LayerMask _layers;
        private readonly Transform _modelRoot;
        private readonly ModelFeatures _features;
        private readonly float _snapRadiusPixels;
        private readonly float _maxRayDistance;
        private readonly List<Candidate> _candidates = new List<Candidate>();

        public Snapper(Camera camera, LayerMask layers, Transform modelRoot, ModelFeatures features,
                       float snapRadiusPixels = 14f, float maxRayDistance = 1000f)
        {
            _camera = camera;
            _layers = layers;
            _modelRoot = modelRoot;
            _features = features;
            _snapRadiusPixels = snapRadiusPixels;
            _maxRayDistance = maxRayDistance;
        }

        public bool TrySnap(Vector2 screenPosition, out SnapResult result)
        {
            Ray ray = _camera.ScreenPointToRay(screenPosition);
            bool hitSurface = Physics.Raycast(ray, out RaycastHit hit, _maxRayDistance, _layers);

            float radius = _snapRadiusPixels * _camera.pixelHeight / ReferenceScreenHeight;
            float maxDistance = hitSurface ? hit.distance + BehindSurfaceSlack : float.MaxValue;

            if (TryFindCorner(screenPosition, radius, maxDistance, out Vector3 point))
            {
                result = new SnapResult(point, SnapKind.Corner);
                return true;
            }
            if (TryFindEdge(ray, screenPosition, radius, maxDistance, out point))
            {
                result = new SnapResult(point, SnapKind.Edge);
                return true;
            }
            if (hitSurface)
            {
                result = new SnapResult(hit.point, SnapKind.Surface);
                return true;
            }

            result = default;
            return false;
        }

        private bool TryFindCorner(Vector2 screen, float radius, float maxDistance, out Vector3 corner)
        {
            _candidates.Clear();
            foreach (Vector3 local in _features.Corners)
                Consider(_modelRoot.TransformPoint(local), screen, radius, maxDistance);
            return TryPickVisible(out corner);
        }

        private bool TryFindEdge(Ray ray, Vector2 screen, float radius, float maxDistance, out Vector3 point)
        {
            // Work in ModelRoot space: transform the ray once instead of every edge.
            Vector3 origin = _modelRoot.InverseTransformPoint(ray.origin);
            Vector3 direction = _modelRoot.InverseTransformDirection(ray.direction);

            _candidates.Clear();
            foreach (FeatureEdge edge in _features.Edges)
            {
                Vector3 local = ClosestPointOnSegmentToLine(edge.A, edge.B, origin, direction);
                Consider(_modelRoot.TransformPoint(local), screen, radius, maxDistance);
            }
            return TryPickVisible(out point);
        }

        private void Consider(Vector3 world, Vector2 screen, float radius, float maxDistance)
        {
            Vector3 s = _camera.WorldToScreenPoint(world);
            if (s.z <= 0f) return;                                                  // behind the camera
            if ((world - _camera.transform.position).magnitude > maxDistance) return; // behind what's under the cursor

            float d = Vector2.Distance(new Vector2(s.x, s.y), screen);
            if (d <= radius)
                _candidates.Add(new Candidate { ScreenDistance = d, World = world });
        }

        private bool TryPickVisible(out Vector3 point)
        {
            _candidates.Sort(ByScreenDistance);
            foreach (Candidate c in _candidates)
            {
                if (IsVisible(c.World))
                {
                    point = c.World;
                    return true;
                }
            }
            point = default;
            return false;
        }

        /// <summary>True if nothing on the model is in front of the point (it lies on the surface we see).</summary>
        private bool IsVisible(Vector3 world)
        {
            Vector3 from = _camera.transform.position;
            Vector3 toPoint = world - from;
            float distance = toPoint.magnitude;
            float tolerance = Mathf.Max(MinOcclusionTolerance, distance * 0.0005f);
            return !Physics.Raycast(from, toPoint / distance, distance - tolerance, _layers);
        }

        /// <summary>Point on segment AB closest to the infinite line O + t·D.</summary>
        private static Vector3 ClosestPointOnSegmentToLine(Vector3 a, Vector3 b, Vector3 o, Vector3 d)
        {
            Vector3 u = b - a;
            Vector3 w = a - o;
            float uu = Vector3.Dot(u, u);
            float ud = Vector3.Dot(u, d);
            float dd = Vector3.Dot(d, d);
            float uw = Vector3.Dot(u, w);
            float dw = Vector3.Dot(d, w);

            float denominator = uu * dd - ud * ud;
            float s = denominator > 1e-12f
                ? (ud * dw - dd * uw) / denominator
                : -uw / Mathf.Max(uu, 1e-12f);                 // parallel: closest to the ray origin
            return a + u * Mathf.Clamp01(s);
        }
    }
}