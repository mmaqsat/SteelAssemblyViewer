using System.Collections.Generic;
using UnityEngine;

namespace Viewer.Measure.Snapping
{
    /// <summary>
    /// Finds corners and sharp edges in an imported mesh:
    /// 1. weld vertices by position (imported meshes split vertices at hard edges),
    /// 2. an edge is sharp if it is open, non-manifold, or its faces differ by more than SharpAngle,
    /// 3. a corner is a vertex with 3+ sharp edges, or 2 sharp edges that turn by more than CornerTurn.
    /// </summary>
    public static class MeshFeatureExtractor
    {
        public const float WeldTolerance = 0.0001f;  // 0.1 mm; model units are metres
        public const float SharpAngle = 30f;         // curved facets bend 10-20°, real edges ~90°
        public const float CornerTurn = 20f;         // smooth hole rims turn less than this per vertex

        private sealed class EdgeFaces
        {
            public int A;
            public int B;
            public Vector3 FirstNormal;
            public int FaceCount;
            public bool Sharp;
        }

        public static void Extract(Mesh mesh, Matrix4x4 toTarget, ModelFeatures into)
        {
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;   // all submeshes

            // 1. Weld duplicated vertices.
            var weldId = new int[vertices.Length];
            var positions = new List<Vector3>();
            var lookup = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 v = vertices[i];
                var key = new Vector3Int(
                    Mathf.RoundToInt(v.x / WeldTolerance),
                    Mathf.RoundToInt(v.y / WeldTolerance),
                    Mathf.RoundToInt(v.z / WeldTolerance));

                if (!lookup.TryGetValue(key, out int id))
                {
                    id = positions.Count;
                    positions.Add(v);
                    lookup.Add(key, id);
                }
                weldId[i] = id;
            }

            // 2. Map each edge to the faces that share it.
            var edges = new Dictionary<long, EdgeFaces>();
            for (int t = 0; t < triangles.Length; t += 3)
            {
                int a = weldId[triangles[t]];
                int b = weldId[triangles[t + 1]];
                int c = weldId[triangles[t + 2]];
                if (a == b || b == c || a == c) continue;   // degenerate after welding

                Vector3 normal = Vector3.Cross(positions[b] - positions[a], positions[c] - positions[a]);
                if (normal.sqrMagnitude < 1e-20f) continue;
                normal.Normalize();

                AddFace(edges, a, b, normal);
                AddFace(edges, b, c, normal);
                AddFace(edges, c, a, normal);
            }

            // 3. Keep sharp edges and count sharp edges per vertex.
            var neighbours = new Dictionary<int, List<int>>();
            foreach (EdgeFaces edge in edges.Values)
            {
                bool sharp = edge.FaceCount == 1 || edge.Sharp;
                if (!sharp) continue;

                into.Edges.Add(new FeatureEdge(
                    toTarget.MultiplyPoint3x4(positions[edge.A]),
                    toTarget.MultiplyPoint3x4(positions[edge.B])));
                AddNeighbour(neighbours, edge.A, edge.B);
                AddNeighbour(neighbours, edge.B, edge.A);
            }

            // 4. Corners: 3+ sharp edges, or 2 that really turn.
            float straightLimit = -Mathf.Cos(CornerTurn * Mathf.Deg2Rad);
            foreach (KeyValuePair<int, List<int>> pair in neighbours)
            {
                List<int> n = pair.Value;
                Vector3 p = positions[pair.Key];

                bool corner = n.Count >= 3;
                if (n.Count == 2)
                {
                    Vector3 d1 = (positions[n[0]] - p).normalized;
                    Vector3 d2 = (positions[n[1]] - p).normalized;
                    corner = Vector3.Dot(d1, d2) > straightLimit;   // -1 = straight line through p
                }

                if (corner) into.Corners.Add(toTarget.MultiplyPoint3x4(p));
            }
        }

        private static void AddFace(Dictionary<long, EdgeFaces> edges, int a, int b, Vector3 normal)
        {
            int lo = Mathf.Min(a, b);
            int hi = Mathf.Max(a, b);
            long key = ((long)lo << 32) | (uint)hi;

            if (!edges.TryGetValue(key, out EdgeFaces edge))
            {
                edges.Add(key, new EdgeFaces { A = lo, B = hi, FirstNormal = normal, FaceCount = 1 });
                return;
            }

            edge.FaceCount++;
            edge.Sharp = edge.FaceCount > 2 || Vector3.Angle(edge.FirstNormal, normal) > SharpAngle;
        }

        private static void AddNeighbour(Dictionary<int, List<int>> map, int from, int to)
        {
            if (!map.TryGetValue(from, out List<int> list))
            {
                list = new List<int>(3);
                map.Add(from, list);
            }
            list.Add(to);
        }
    }
}