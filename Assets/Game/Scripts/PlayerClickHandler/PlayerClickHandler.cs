using UnityEngine;

public class PlayerClickHandler : MonoBehaviour
{
    private const int LeftMouseButtonCode = 0;

    [SerializeField] private Camera _camera;
    [SerializeField] private float _maxDistance = 50f;
    [SerializeField] private LayerMask _layer;

    private void Update()
    {
        if (Input.GetMouseButtonDown(LeftMouseButtonCode))
            OnMouseDown();
    }

    private void OnMouseDown()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layer) == false)
            return;

        if (hit.collider.TryGetComponent(out Tank tank))
            tank.TryToStartMovement();
    }
}