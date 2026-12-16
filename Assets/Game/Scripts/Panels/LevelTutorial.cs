using System.Collections.Generic;
using TankVsMonsters.Bullets;
using TankVsMonsters.Conveyors;
using TankVsMonsters.Economy;
using TankVsMonsters.Spawners;
using TankVsMonsters.Tanks;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    [DisallowMultipleComponent]
    public class LevelTutorial : MonoBehaviour
    {
        private const string ProgressKey = "Progress_TutorialCompleted";
        private const string PrefabPath = "LevelTutorial";

        [SerializeField] private TutorialPointer _pointer;
        [SerializeField] private GameObject _card;
        [SerializeField] private Button _skipButton;
        [SerializeField] private GameObject _launch;
        [SerializeField] private GameObject _another;
        [SerializeField] private GameObject _lap;
        [SerializeField] private GameObject _defense;
        [SerializeField] private GameObject _positions;
        [SerializeField] private GameObject _attack;
        [SerializeField, Min(1f)] private float _tipDuration = 4.5f;

        private readonly HashSet<Tank> _launched = new();

        private IReadOnlyList<Tank> _tanks;
        private Conveyor[] _conveyors;
        private EnemySpawner _enemies;
        private TrackCounter _counter;
        private GameObject _current;
        private float _remainingTime;
        private bool _waitingForLaunch;
        private bool _attackStarted;

        public static void TryShow(IReadOnlyList<Tank> tanks, Conveyor[] conveyors, EnemySpawner enemies)
        {
            if (PlayerPrefs.GetInt(ProgressKey, 0) != 0 || tanks.Count == 0 || enemies == null ||
                conveyors == null || conveyors.Length == 0)
            {
                return;
            }

            TrackCounter counter = FindFirstObjectByType<TrackCounter>();
            Camera camera = Camera.main;
            GameObject prefab = Resources.Load<GameObject>(PrefabPath);

            if (counter == null || camera == null || prefab == null || prefab.TryGetComponent(out LevelTutorial tutorial) == false)
            {
                return;
            }

            LevelTutorial instance = Instantiate(tutorial, counter.transform.parent);
            instance.Initialize(tanks, conveyors, enemies, counter, camera);
        }

        public static void ResetProgress()
        {
            PlayerPrefs.DeleteKey(ProgressKey);
            PlayerPrefs.Save();
        }

        private void Initialize(IReadOnlyList<Tank> tanks, Conveyor[] conveyors, EnemySpawner enemies, TrackCounter counter, Camera camera)
        {
            _tanks = new List<Tank>(tanks);
            _conveyors = conveyors;
            _enemies = enemies;
            _counter = counter;
            _pointer.Initialize(camera);

            foreach (Tank tank in _tanks)
            {
                tank.Launched += OnTankLaunched;
                tank.AttackReadied += OnAttackReadied;
            }

            _skipButton.onClick.AddListener(Complete);
            Show(_launch);
            UpdatePointer();

            _waitingForLaunch = true;
            _enemies.SetWaitingForLaunch(true);
        }

        private void OnDestroy()
        {
            if (_tanks == null)
            {
                return;
            }

            ResumeEnemies();

            foreach (Tank tank in _tanks)
            {
                if (tank != null)
                {
                    tank.Launched -= OnTankLaunched;
                    tank.AttackReadied -= OnAttackReadied;
                }
            }

            if (_skipButton != null)
            {
                _skipButton.onClick.RemoveListener(Complete);
            }
        }

        private void LateUpdate()
        {
            if (Time.timeScale <= 0f || PlatformStore.IsBusy || _tanks == null)
            {
                return;
            }

            if (_current == _launch || _current == _another || _current == _lap)
            {
                UpdatePointer();

                return;
            }

            if (_current == null)
            {
                if (_attackStarted || _enemies.CollectionComplete)
                {
                    Show(_attack);
                }

                return;
            }

            _remainingTime -= Time.deltaTime;

            if (_remainingTime > 0f)
            {
                return;
            }

            if (_current == _defense)
            {
                Show(_positions);
            }
            else if (_current == _positions)
            {
                Show(null);
            }
            else
            {
                Complete();
            }
        }

        private void OnAttackReadied(Tank tank)
        {
            _attackStarted = true;

            if (_current == _lap || _current == _another)
            {
                Show(_defense);
            }
        }

        private void OnTankLaunched(Tank tank)
        {
            ResumeEnemies();

            if (_current == _launch)
            {
                Show(_another);
            }
            else if (_current == _another)
            {
                Show(_lap);
            }
            else if (_current == _lap && _launched.Contains(tank))
            {
                Show(_defense);
            }

            _launched.Add(tank);
        }

        private void ResumeEnemies()
        {
            if (_waitingForLaunch && _enemies != null)
            {
                _waitingForLaunch = false;
                _enemies.SetWaitingForLaunch(false);
            }
        }

        private void UpdatePointer()
        {
            if (_counter.Count >= TankTrack.Capacity)
            {
                _pointer.Hide();

                return;
            }

            Tank best = null;
            Transform target = null;
            int bestScore = 0;

            foreach (Tank tank in _tanks)
            {
                if (tank.IsFirstInQueue == false)
                {
                    continue;
                }

                int score = _launched.Contains(tank) ? _conveyors.Length : 0;

                foreach (Conveyor conveyor in _conveyors)
                {
                    if (conveyor == null || conveyor.TryPeekNextBullet(out Bullet bullet) == false || bullet.Color != tank.Color)
                    {
                        continue;
                    }

                    score++;

                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = tank;
                        target = bullet.transform;
                    }
                }
            }

            _pointer.PointAt(best, target);
        }

        private void Show(GameObject step)
        {
            if (_current != null)
            {
                _current.SetActive(false);
            }

            _pointer.Hide();
            _current = step;
            _card.SetActive(step != null);

            if (_current != null)
            {
                _current.SetActive(true);
            }

            _remainingTime = _tipDuration;
        }

        private void Complete()
        {
            ResumeEnemies();
            PlayerPrefs.SetInt(ProgressKey, 1);
            PlayerPrefs.Save();
            Destroy(gameObject);
        }
    }
}