using TankVsMonsters.Tanks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TankVsMonsters.Input
{
    public class PlayerClickHandler : MonoBehaviour
    {
        private const int LeftMouseButtonCode = 0;

        [SerializeField] private Camera _camera;
        [SerializeField] private float _maxDistance = 50f;
        [SerializeField] private LayerMask _layer;

        private void LateUpdate()
        {
            if (Time.timeScale <= 0f || UnityEngine.Input.GetMouseButtonDown(LeftMouseButtonCode) == false)
            {
                return;
            }

            if (EventSystem.current != null)
            {
                int pointerId = UnityEngine.Input.touchCount > 0 ? UnityEngine.Input.GetTouch(0).fingerId : -1;

                if (EventSystem.current.IsPointerOverGameObject(pointerId))
                {
                    return;
                }
            }

            TrySelectTank();
        }

        private void TrySelectTank()
        {
            Ray ray = _camera.ScreenPointToRay(UnityEngine.Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layer) == false)
            {
                return;
            }

            if (hit.collider.TryGetComponent(out Tank tank))
            {
                tank.TryToStartMovement();
            }
        }
    }
}