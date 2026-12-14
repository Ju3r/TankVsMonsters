using UnityEngine;

namespace TankVsMonsters.Core
{
    public struct PoseBlend
    {
        private const float Epsilon = 0.0001f;

        public static readonly PoseBlend None = default;

        private readonly Vector3 _offset;
        private readonly float _blendDistance;
        private float _travelled;

        public PoseBlend(Vector3 offset, float blendDistance)
        {
            _offset = offset;
            _blendDistance = blendDistance;
            _travelled = 0f;
        }

        public void SetTravel(float travel)
        {
            _travelled = travel;
        }

        public void AddTravel(float delta)
        {
            _travelled += delta;
        }

        public Vector3 Evaluate()
        {
            float blendProgress = _blendDistance <= Epsilon ? 1f : Mathf.Clamp01(_travelled / _blendDistance);

            return Vector3.Lerp(_offset, Vector3.zero, blendProgress);
        }
    }
}