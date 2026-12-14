using UnityEngine;

namespace TankVsMonsters.UI.Panels
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class AdaptiveCanvas : MonoBehaviour
    {
        [SerializeField] private RectTransform _safeArea;
        [SerializeField] private RectTransform _dialogs;
        [SerializeField] private RectTransform _background;

        private RectTransform _canvas;
        private Rect _lastArea;
        private Vector2 _lastSize;
        private Vector2 _lastResolution;

        private void OnEnable()
        {
            _canvas = GetComponent<RectTransform>();
            _lastSize = Vector2.zero;

            LateUpdate();
        }

        private void LateUpdate()
        {
            if (_safeArea == null || _dialogs == null || _canvas == null)
            {
                return;
            }

            Rect area = Screen.safeArea;
            Vector2 size = _canvas.rect.size;
            Vector2 resolution = new Vector2(Screen.width, Screen.height);

            if (area.width <= 0f || area.height <= 0f || size.x <= 0f || size.y <= 0f ||
                resolution.x <= 0f || resolution.y <= 0f)
            {
                return;
            }

            if (_lastArea == area && _lastSize == size && _lastResolution == resolution)
            {
                return;
            }

            _lastArea = area;
            _lastSize = size;
            _lastResolution = resolution;

            _safeArea.anchorMin = new Vector2(area.xMin / resolution.x, area.yMin / resolution.y);
            _safeArea.anchorMax = new Vector2(area.xMax / resolution.x, area.yMax / resolution.y);

            Vector2 available = _safeArea.rect.size;
            Vector2 design = _dialogs.rect.size;

            _dialogs.localScale = Vector3.one * Mathf.Min(available.x / design.x, available.y / design.y);

            if (_background != null)
            {
                Vector2 image = _background.rect.size;

                _background.localScale = Vector3.one * Mathf.Max(size.x / image.x, size.y / image.y);
            }
        }
    }
}