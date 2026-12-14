using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.Levels
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public class LevelCamera : MonoBehaviour
    {
        private const float WideAspect = 1.4f;
        private const float HudFraction = 0.17f;

        [SerializeField] private float _minimumWidth = 18.4f;
        [SerializeField] private float _portraitHeight = 33.3f;
        [SerializeField] private float _landscapeHeight = 27.5f;
        [SerializeField] private float _portraitAngle = 54f;
        [SerializeField] private float _landscapeAngle = 40f;
        [SerializeField] private float _distance = 31f;
        [SerializeField] private Vector3 _focus = new Vector3(0f, 0f, 0.65f);

        [SerializeField] private float _overviewWidth = 28.5f;
        [SerializeField] private Button _overviewButton;
        [SerializeField] private GameObject _overviewLabel;
        [SerializeField] private GameObject _zoomLabel;

        private Camera _camera;
        private bool _isOverview;
        private Rect _safeArea;
        private Vector2 _resolution;
        private float _aspect;

        private void Awake()
        {
            _camera = GetComponent<Camera>();

            UpdateFraming();
        }

        private void OnEnable()
        {
            _overviewButton.onClick.AddListener(OnOverviewClicked);
        }

        private void OnDisable()
        {
            _overviewButton.onClick.RemoveListener(OnOverviewClicked);
        }

        private void OnOverviewClicked()
        {
            _isOverview = _isOverview == false;
            _resolution = Vector2.zero;

            UpdateFraming();
        }

        private void LateUpdate()
        {
            UpdateFraming();
        }

        private void UpdateFraming()
        {
            Rect area = Screen.safeArea;
            Vector2 resolution = new Vector2(Screen.width, Screen.height);

            if (_camera.orthographic == false || area.width <= 0f || area.height <= 0f ||
                resolution.x <= 0f || resolution.y <= 0f || _camera.aspect <= 0f)
            {
                return;
            }

            if (_safeArea == area && _resolution == resolution && Mathf.Approximately(_aspect, _camera.aspect))
            {
                return;
            }

            _safeArea = area;
            _resolution = resolution;
            _aspect = _camera.aspect;

            bool isWide = area.width >= area.height * WideAspect;
            float hudHeight = isWide ? 0f : Mathf.Min(resolution.x, resolution.y) * HudFraction;
            float availableHeight = Mathf.Max(1f, area.height - hudHeight);
            float minimumHeight = isWide ? _landscapeHeight : _portraitHeight;
            float height = Mathf.Max(minimumHeight * resolution.y / availableHeight,
                _minimumWidth * resolution.x / (area.width * _aspect));

            float overviewHeight = _overviewWidth * resolution.x / (area.width * _aspect);
            bool canZoomOut = height < overviewHeight;

            if (canZoomOut == false)
            {
                _isOverview = false;
            }

            _overviewButton.gameObject.SetActive(canZoomOut);
            _overviewLabel.SetActive(_isOverview == false);
            _zoomLabel.SetActive(_isOverview);

            if (_isOverview)
            {
                height = overviewHeight;
            }

            _camera.orthographicSize = height * 0.5f;
            transform.rotation = Quaternion.Euler(isWide ? _landscapeAngle : _portraitAngle, 0f, 0f);

            float offsetX = 0.5f - (area.xMin + area.width * 0.5f) / resolution.x;
            float offsetY = 0.5f - (area.yMin + availableHeight * 0.5f) / resolution.y;

            transform.position = _focus - transform.forward * _distance +
                transform.right * (offsetX * height * _aspect) + transform.up * (offsetY * height);
        }
    }
}