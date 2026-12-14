using UnityEngine;
using UnityEngine.Pool;

namespace TankVsMonsters.Spawners
{
    public abstract class Spawner<T> : MonoBehaviour where T : MonoBehaviour
    {
        [SerializeField] private T _prefab;
        [SerializeField] private int _initialPoolSize = 50;
        [SerializeField] private int _maxPoolSize = 100;

        private ObjectPool<T> _pool;

        protected virtual void Awake()
        {
            _pool = new ObjectPool<T>(Create, OnGet, OnRelease, OnDestroyObject, false, _initialPoolSize, _maxPoolSize);
        }

        protected T Get()
        {
            return _pool.Get();
        }

        protected void Release(T obj)
        {
            _pool.Release(obj);
        }

        protected virtual void Subscribe(T obj)
        {
        }

        protected virtual void OnSpawned(T obj)
        {
        }

        protected virtual void OnReleased(T obj)
        {
        }

        private T Create()
        {
            T obj = Instantiate(_prefab);

            Subscribe(obj);

            return obj;
        }

        private void OnGet(T obj)
        {
            obj.gameObject.SetActive(true);

            OnSpawned(obj);
        }

        private void OnRelease(T obj)
        {
            obj.gameObject.SetActive(false);

            OnReleased(obj);
        }

        private void OnDestroyObject(T obj)
        {
            Destroy(obj.gameObject);
        }
    }
}