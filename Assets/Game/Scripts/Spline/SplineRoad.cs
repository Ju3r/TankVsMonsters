using UnityEngine;
using UnityEngine.Splines;

namespace TankVsMonsters.Splines
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class SplineRoad : MonoBehaviour
    {
        private const float MinDirectionSqrMagnitude = 0.0001f;
        private const int MinSegments = 8;
        private const int MaxSegments = 32000;

        [SerializeField] private SplineContainer _spline;
        [SerializeField, Min(0.1f)] private float _width = 2f;
        [SerializeField] private float _heightOffset = -0.5f;
        [SerializeField, Min(0.1f)] private float _tileLength = 2f;
        [SerializeField, Min(MinSegments)] private int _segments = 128;

        [SerializeField, HideInInspector] private Mesh _bakedMesh;

        private Mesh _temporaryMesh;
        private bool _requiresRebuild;
        private bool _initialized;

        private void OnEnable()
        {
            Spline.Changed += OnSplineChanged;
            _initialized = true;

            if (_bakedMesh != null)
            {
                GetComponent<MeshFilter>().sharedMesh = _bakedMesh;

                return;
            }

            Rebuild();
        }

        private void OnDisable()
        {
            Spline.Changed -= OnSplineChanged;
            _initialized = false;

            if (_temporaryMesh == null)
            {
                return;
            }

            MeshFilter filter = GetComponent<MeshFilter>();

            if (filter != null && filter.sharedMesh == _temporaryMesh)
            {
                filter.sharedMesh = _bakedMesh;
            }

            if (Application.isPlaying)
            {
                Destroy(_temporaryMesh);
            }
            else
            {
                DestroyImmediate(_temporaryMesh);
            }

            _temporaryMesh = null;
        }

        private void OnValidate()
        {
            if (_initialized)
            {
                _requiresRebuild = true;
            }
        }

        private void Update()
        {
            if (_requiresRebuild)
            {
                Rebuild();
            }
        }

        private void OnSplineChanged(Spline spline, int knotIndex, SplineModification modification)
        {
            if (_spline != null && spline == _spline.Spline)
            {
                _requiresRebuild = true;
            }
        }

        private Mesh GetMesh()
        {
#if UNITY_EDITOR
            if (Application.isPlaying == false && _bakedMesh != null)
            {
                UnityEditor.Undo.RecordObject(_bakedMesh, "Update Road");

                return _bakedMesh;
            }
#endif

            if (_temporaryMesh == null)
            {
                _temporaryMesh = new Mesh { name = gameObject.name, hideFlags = HideFlags.DontSave };
            }

            return _temporaryMesh;
        }

        private void Rebuild()
        {
            _requiresRebuild = false;

            if (_spline == null || _spline.Spline == null || _spline.Spline.Count < 2)
            {
                return;
            }

            int count = Mathf.Clamp(_segments, MinSegments, MaxSegments);
            Vector3[] vertices = new Vector3[(count + 1) * 2];
            Vector2[] uv = new Vector2[vertices.Length];
            int[] triangles = new int[count * 6];

            float tileCount = Mathf.Max(1f, Mathf.Round(_spline.CalculateLength() / _tileLength));

            for (int i = 0; i <= count; i++)
            {
                float progress = i / (float)count;
                Vector3 center = _spline.EvaluatePosition(progress);
                Vector3 tangent = _spline.EvaluateTangent(progress);

                if (tangent.sqrMagnitude < MinDirectionSqrMagnitude)
                {
                    float step = 1f / count;
                    Vector3 previous = _spline.EvaluatePosition(Mathf.Max(0f, progress - step));
                    Vector3 next = _spline.EvaluatePosition(Mathf.Min(1f, progress + step));

                    tangent = next - previous;
                }

                center.y += _heightOffset;

                Vector3 offset = Vector3.Cross(Vector3.up, tangent).normalized * (_width * 0.5f);
                int index = i * 2;

                vertices[index] = transform.InverseTransformPoint(center - offset);
                vertices[index + 1] = transform.InverseTransformPoint(center + offset);
                uv[index] = new Vector2(0f, progress * tileCount);
                uv[index + 1] = new Vector2(1f, progress * tileCount);

                if (i == count)
                {
                    continue;
                }

                int triangle = i * 6;

                triangles[triangle] = index;
                triangles[triangle + 1] = index + 2;
                triangles[triangle + 2] = index + 1;
                triangles[triangle + 3] = index + 1;
                triangles[triangle + 4] = index + 2;
                triangles[triangle + 5] = index + 3;
            }

            Mesh mesh = GetMesh();

            mesh.Clear();
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            GetComponent<MeshFilter>().sharedMesh = mesh;

#if UNITY_EDITOR
            if (mesh == _bakedMesh)
            {
                UnityEditor.EditorUtility.SetDirty(mesh);
            }
#endif
        }
    }
}