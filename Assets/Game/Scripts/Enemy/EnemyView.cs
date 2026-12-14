using TankVsMonsters.Enums;
using UnityEngine;

namespace TankVsMonsters.Enemies
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter))]
    public class EnemyView : MonoBehaviour
    {
        [SerializeField] private Mesh _redMesh;
        [SerializeField] private Mesh _blueMesh;
        [SerializeField] private Mesh _yellowMesh;
        [SerializeField] private Mesh _greenMesh;
        [SerializeField] private float _stepSpeed = 5f;
        [SerializeField] private float _stepHeight = 0.08f;
        [SerializeField] private float _turnAngle = 30f;
        [SerializeField] private float _tiltAngle = 6f;

        private Enemy _enemy;
        private MeshFilter _meshFilter;
        private Vector3 _startPosition;
        private float _stepTime;

        private void Awake()
        {
            _enemy = GetComponentInParent<Enemy>();
            _meshFilter = GetComponent<MeshFilter>();
            _startPosition = transform.localPosition;
        }

        private void OnEnable()
        {
            if (_enemy == null)
            {
                return;
            }

            _enemy.ColorChanged += OnColorChanged;

            OnColorChanged(_enemy.Color);
        }

        private void OnDisable()
        {
            if (_enemy != null)
            {
                _enemy.ColorChanged -= OnColorChanged;
            }
        }

        private void LateUpdate()
        {
            if (_enemy == null)
            {
                return;
            }

            _stepTime += _stepSpeed * Time.deltaTime;

            float step = Mathf.Sin(_stepTime);
            float turn = -_enemy.transform.forward.x * _turnAngle;

            transform.localPosition = _startPosition + Vector3.up * (Mathf.Abs(step) * _stepHeight);
            transform.rotation = Quaternion.Euler(0f, turn, step * _tiltAngle);
        }

        private void OnColorChanged(GameColor color)
        {
            Mesh mesh = color switch
            {
                GameColor.Red => _redMesh,
                GameColor.Blue => _blueMesh,
                GameColor.Yellow => _yellowMesh,
                GameColor.Green => _greenMesh,
                _ => _redMesh
            };

            if (mesh != null)
            {
                _meshFilter.sharedMesh = mesh;
            }

            _stepTime = (int)color * Mathf.PI * 0.5f;
        }
    }
}