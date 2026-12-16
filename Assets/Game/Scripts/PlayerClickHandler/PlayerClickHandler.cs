using TankVsMonsters.Economy;
using TankVsMonsters.Spawners;
using TankVsMonsters.Tanks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TankVsMonsters.Input
{
    public class PlayerClickHandler : MonoBehaviour
    {
        private const int LeftMouseButtonCode = 0;
        private const int MousePointerId = -1;

        [SerializeField] private Camera _camera;
        [SerializeField] private TankSpawner _tankSpawner;
        [SerializeField] private float _maxDistance = 60f;
        [SerializeField] private LayerMask _layer;
        [SerializeField, Min(0f)] private float _touchRadius = 0.065f;

        private void LateUpdate()
        {
            if (Time.timeScale <= 0f || PlatformStore.IsBusy)
            {
                return;
            }

            if (UnityEngine.Input.touchCount > 0)
            {
                Touch touch = UnityEngine.Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    TrySelectTank(touch.position, touch.fingerId);
                }

                return;
            }

            if (UnityEngine.Input.GetMouseButtonDown(LeftMouseButtonCode))
            {
                TrySelectTank(UnityEngine.Input.mousePosition, MousePointerId);
            }
        }

        private void TrySelectTank(Vector2 position, int pointerId)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(pointerId))
            {
                return;
            }

            Ray ray = _camera.ScreenPointToRay(position);

            if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layer) &&
                hit.collider.TryGetComponent(out Tank tank))
            {
                tank.TryToStartMovement();

                return;
            }

            Tank nearestTank = FindNearestTank(position);

            if (nearestTank != null)
            {
                nearestTank.TryToStartMovement();
            }
        }

        private Tank FindNearestTank(Vector2 position)
        {
            if (_tankSpawner == null)
            {
                return null;
            }

            float radius = Mathf.Min(Screen.width, Screen.height) * _touchRadius;
            float nearestDistance = radius * radius;
            Tank nearestTank = null;

            for (int i = 0; i < _tankSpawner.LineCount; i++)
            {
                Tank tank = _tankSpawner.GetFirstTank(i);

                if (tank == null || tank.IsFirstInQueue == false)
                {
                    continue;
                }

                Vector2 center = _camera.WorldToScreenPoint(tank.transform.position);
                float distance = (center - position).sqrMagnitude;

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestTank = tank;
                }
            }

            return nearestTank;
        }
    }
}