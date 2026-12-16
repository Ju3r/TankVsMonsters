using TankVsMonsters.AttackPositions;
using TankVsMonsters.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    public class BonusPositionButton : MonoBehaviour
    {
        [SerializeField] private AttackPositionHandler _handler;
        [SerializeField] private AttackPosition _position;
        [SerializeField] private Camera _camera;
        [SerializeField] private RectTransform _hud;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private Button _button;
        [SerializeField] private Text _caption;
        [SerializeField] private string _placement;

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClicked);
            PlatformStore.Changed += Refresh;

            Refresh();
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClicked);
            PlatformStore.Changed -= Refresh;
        }

        private void LateUpdate()
        {
            Vector3 point = _camera.WorldToScreenPoint(_position.transform.position);

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_hud, point, null, out Vector2 local))
            {
                _panel.anchoredPosition = local;
                _panel.localScale = Vector3.one * GetButtonScale(local);
            }
        }

        private float GetButtonScale(Vector2 center)
        {
            if (Screen.width <= Screen.height || _panel.rect.width <= 0f)
            {
                return 1f;
            }

            Vector3 point = _camera.WorldToScreenPoint(_position.transform.TransformPoint(Vector3.right));

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_hud, point, null, out Vector2 offset) == false)
            {
                return 1f;
            }

            float width = Mathf.Abs(offset.x - center.x);

            return Mathf.Min(1f, width / _panel.rect.width);
        }

        private void Refresh()
        {
            _button.interactable = PlatformStore.IsBusy == false && PlatformStore.IsReady;
        }

        private void OnClicked()
        {
            if (_handler.IsLocked(_position) == false)
            {
                return;
            }

            PlatformStore.Watch(_placement, OnAdCompleted);
        }

        private void OnAdCompleted(bool earned)
        {
            if (this == null)
            {
                return;
            }

            if (earned)
            {
                _handler.Unlock(_position);
                gameObject.SetActive(false);
            }
            else
            {
                _caption.text = ShopText.Localize("Retry", "Повтор", "Tekrar");
            }
        }
    }
}