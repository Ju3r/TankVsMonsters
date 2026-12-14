using UnityEngine;

namespace TankVsMonsters.Core
{
    public class PoolObject : MonoBehaviour
    {
        public virtual void Activate()
        {
            gameObject.SetActive(true);
        }

        public virtual void Deactivate()
        {
            gameObject.SetActive(false);
        }
    }
}