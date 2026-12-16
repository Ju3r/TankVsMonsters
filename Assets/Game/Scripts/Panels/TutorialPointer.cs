using TankVsMonsters.Economy;
using TankVsMonsters.Tanks;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    [DisallowMultipleComponent]
    public class TutorialPointer : MonoBehaviour
    {
        [SerializeField] private RectTransform _area;
        [SerializeField] private RectTransform _tankRing;
        [SerializeField] private RectTransform _bulletRing;
        [SerializeField] private RectTransform _arrow;
        [SerializeField] private Button _arrowButton;

        private Camera _camera;
        private Tank _tank;
        private float _phase;

        private void OnEnable()
        {
            _arrowButton.onClick.AddListener(OnArrowClicked);
        }

        private void OnDisable()
        {
            _arrowButton.onClick.RemoveListener(OnArrowClicked);
        }

        public void Initialize(Camera camera)
        {
            _camera = camera;
        }

        public void PointAt(Tank tank, Transform bullet)
        {
            if (tank == null || bullet == null)
            {
                Hide();

                return;
            }

            Vector3 center = tank.transform.position + Vector3.up * 0.2f;

            if (TryProject(center, out Vector2 position) == false ||
                TryProject(center + Vector3.right, out Vector2 offset) == false ||
                TryProject(bullet.position, out Vector2 pickup) == false)
            {
                Hide();

                return;
            }

            _tank = tank;
            _phase += Time.deltaTime * 6f;

            float pulse = Mathf.Sin(_phase);
            float unit = Mathf.Abs(offset.x - position.x);
            float diameter = Mathf.Max(70f, unit * 2.45f);
            float arrowSize = Mathf.Clamp(diameter * 0.78f, 76f, 122f);
            float pickupSize = Mathf.Max(44f, unit * 1.24f);

            _tankRing.anchoredPosition = position;
            _tankRing.sizeDelta = new Vector2(diameter, diameter);
            _bulletRing.anchoredPosition = pickup;
            _bulletRing.sizeDelta = new Vector2(pickupSize, pickupSize) * (1f + pulse * 0.07f);
            _arrow.anchoredPosition = new Vector2(position.x, position.y + diameter * 0.42f + 10f + pulse * 9f);
            _arrow.sizeDelta = new Vector2(arrowSize, arrowSize);

            if (_tankRing.gameObject.activeSelf == false)
            {
                SetVisible(true);
            }
        }

        public void Hide()
        {
            _tank = null;

            if (_tankRing.gameObject.activeSelf)
            {
                SetVisible(false);
            }
        }

        private bool TryProject(Vector3 position, out Vector2 local)
        {
            Vector3 point = _camera.WorldToScreenPoint(position);

            return RectTransformUtility.ScreenPointToLocalPointInRectangle(_area, point, null, out local);
        }

        private void SetVisible(bool visible)
        {
            _tankRing.gameObject.SetActive(visible);
            _bulletRing.gameObject.SetActive(visible);
            _arrow.gameObject.SetActive(visible);
        }

        private void OnArrowClicked()
        {
            if (_tank != null && Time.timeScale > 0f && PlatformStore.IsBusy == false)
            {
                _tank.TryToStartMovement();
            }
        }
    }
}