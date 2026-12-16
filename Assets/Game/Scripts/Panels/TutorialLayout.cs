using UnityEngine;

namespace TankVsMonsters.UI.Panels
{
    [DisallowMultipleComponent]
    public class TutorialLayout : MonoBehaviour
    {
        private const float WideAspect = 1.4f;
        private const float FieldMargin = 386f;
        private const float SideSpace = 546f;

        [SerializeField] private RectTransform _area;
        [SerializeField] private RectTransform _card;
        [SerializeField] private RectTransform _divider;
        [SerializeField] private RectTransform[] _titles;
        [SerializeField] private RectTransform[] _hints;

        private Vector2 _lastSize;

        private void LateUpdate()
        {
            Vector2 size = _area.rect.size;

            if (_lastSize == size || size.x <= 0f || size.y <= 0f)
            {
                return;
            }

            _lastSize = size;

            bool wide = size.x >= size.y * WideAspect;
            bool besideCounter = size.x >= 1346f;
            float width = wide ? 564f : 1000f;
            float availableWidth = wide ? size.x * 0.5f - FieldMargin : size.x - (besideCounter ? SideSpace : 40f);
            float scale = Mathf.Clamp(availableWidth / width, 0.5f, 1f);

            _card.sizeDelta = new Vector2(width, wide ? 454f : 238f);
            _card.localScale = Vector3.one * scale;
            _card.anchoredPosition = wide
                ? new Vector2(-size.x * 0.5f + 32f + width * scale * 0.5f, -264f)
                : besideCounter ? new Vector2(74f, -24f) : new Vector2(0f, -264f);

            _divider.anchoredPosition = new Vector2(0f, wide ? -188f : -108f);

            foreach (RectTransform title in _titles)
            {
                title.anchoredPosition = wide ? new Vector2(0f, 84f) : new Vector2(-59f, 65f);
                title.sizeDelta = new Vector2(wide ? 500f : 544f, 81f);
            }

            foreach (RectTransform hint in _hints)
            {
                hint.anchoredPosition = new Vector2(0f, wide ? -88f : -51f);
                hint.sizeDelta = wide ? new Vector2(510f, 246f) : new Vector2(942f, 116f);
            }
        }
    }
}