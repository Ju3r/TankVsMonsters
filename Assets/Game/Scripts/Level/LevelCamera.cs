using UnityEngine;

namespace TankVsMonsters.Levels
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public class LevelCamera : MonoBehaviour
    {
        [SerializeField] private float _minimumWidth = 30f;

        private Camera _camera;
        private float _initialSize;
        private float _aspect;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _initialSize = _camera.orthographicSize;
        }

        private void LateUpdate()
        {
            if (_camera.orthographic == false || Mathf.Approximately(_aspect, _camera.aspect))
            {
                return;
            }

            _aspect = _camera.aspect;
            _camera.orthographicSize = Mathf.Max(_initialSize, _minimumWidth * 0.5f / _aspect);
        }
    }
}