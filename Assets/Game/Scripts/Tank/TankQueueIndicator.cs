using UnityEngine;

namespace TankVsMonsters.Tanks
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Tank))]
    public class TankQueueIndicator : MonoBehaviour
    {
        [SerializeField] private GameObject _collectIndicator;
        [SerializeField] private GameObject _attackIndicator;

        private Tank _tank;

        private void Awake()
        {
            _tank = GetComponent<Tank>();
        }

        private void LateUpdate()
        {
            bool isReady = _tank.IsFirstInQueue;

            SetVisible(_collectIndicator, isReady && _tank.HasFullAmmo == false);
            SetVisible(_attackIndicator, isReady && _tank.HasFullAmmo);
        }

        private void SetVisible(GameObject indicator, bool isVisible)
        {
            if (indicator != null && indicator.activeSelf != isVisible)
            {
                indicator.SetActive(isVisible);
            }
        }
    }
}