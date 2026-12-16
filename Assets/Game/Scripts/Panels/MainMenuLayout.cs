using TankVsMonsters.Enums;
using TankVsMonsters.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class MainMenuLayout : MonoBehaviour
    {
        private const float WideAspect = 1.22f;

        [SerializeField] private RectTransform _logo;
        [SerializeField] private RectTransform _island;
        [SerializeField] private RectTransform _buttons;
        [SerializeField] private Vector2 _wideSize = new Vector2(1920f, 1040f);
        [SerializeField] private Vector2 _tallSize = new Vector2(1040f, 1580f);

        private Image _logoImage;

        private void OnEnable()
        {
            Refresh();

            if (Application.isPlaying && _logo != null && _logo.TryGetComponent(out _logoImage))
            {
                GameSettings.Instance.LanguageChanged += OnLanguageChanged;

                OnLanguageChanged(GameSettings.Instance.Language);
            }
        }

        private void OnDisable()
        {
            if (_logoImage != null)
            {
                GameSettings.Instance.LanguageChanged -= OnLanguageChanged;
            }
        }

        private void OnLanguageChanged(Language language)
        {
            _logoImage.overrideSprite = language switch
            {
                Language.Russian => null,
                Language.Turkish => Resources.Load<Sprite>("Titles/Turkish"),
                _ => Resources.Load<Sprite>("Titles/English")
            };
        }

        private void OnRectTransformDimensionsChange()
        {
            if (isActiveAndEnabled)
            {
                Refresh();
            }
        }

        private void Refresh()
        {
            if (_logo == null || _island == null || _buttons == null)
            {
                return;
            }

            Vector2 size = GetComponent<RectTransform>().rect.size;
            bool isWide = size.x > size.y * WideAspect;
            Vector2 design = isWide ? _wideSize : _tallSize;
            float scale = Mathf.Min(size.x / design.x, size.y / design.y);

            if (isWide)
            {
                Place(_logo, -510f, 235f, scale * 0.9f, scale);
                Place(_island, 410f, 0f, scale * 1.08f, scale);
                Place(_buttons, -510f, -164f, scale, scale);
            }
            else
            {
                Place(_logo, 0f, 548f, scale, scale);
                Place(_island, 0f, 20f, scale, scale);
                Place(_buttons, 0f, -554f, scale, scale);
            }
        }

        private static void Place(RectTransform item, float x, float y, float scale, float positionScale)
        {
            item.anchoredPosition = new Vector2(x, y) * positionScale;
            item.localScale = Vector3.one * scale;
        }
    }
}