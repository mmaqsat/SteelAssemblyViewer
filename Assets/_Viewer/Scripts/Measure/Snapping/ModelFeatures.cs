using System.Collections.Generic;
using UnityEngine;

namespace Viewer.Measure.Snapping
{
    public readonly struct FeatureEdge
    {
        public readonly Vector3 A;
        public readonly Vector3 B;

        public FeatureEdge(Vector3 a, Vector3 b)
        {
            A = a;
            B = b;
        }
    }

    /// <summary>
    /// Corners and sharp edges of the whole model, in ModelRoot local space.
    /// Built once; stays valid through any rotation because parts never move relative to the root.
    /// </summary>
    public sealed class ModelFeatures
    {
        public List<Vector3> Corners { get; } = new List<Vector3>();
        public List<FeatureEdge> Edges { get; } = new List<FeatureEdge>();

        public static ModelFeatures Build(Transform modelRoot)
        {
            var features = new ModelFeatures();

            foreach (MeshFilter filter in modelRoot.GetComponentsInChildren<MeshFilter>())
            {
                Mesh mesh = filter.sharedMesh;
                if (mesh == null) continue;
                if (!mesh.isReadable)
                {
                    Debug.LogWarning($"{filter.name}: mesh is not readable. Enable Read/Write on the model import.");
                    continue;
                }

                Matrix4x4 toRoot = modelRoot.worldToLocalMatrix * filter.transform.localToWorldMatrix;
                MeshFeatureExtractor.Extract(mesh, toRoot, features);
            }
            return features;
        }
    }
}