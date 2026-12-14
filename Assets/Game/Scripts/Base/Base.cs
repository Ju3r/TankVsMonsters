using System;
using TankVsMonsters.Audio;
using UnityEngine;

namespace TankVsMonsters.Core
{
    [DisallowMultipleComponent]
    public class Base : MonoBehaviour
    {
        public event Action<int, int> LivesChanged;
        public event Action Destroyed;

        public int Lives { get; private set; }

        public int MaxLives => GameplayRules.BaseLives;

        public bool IsDestroyed => Lives <= 0;

        private void Awake()
        {
            ResetLives();
        }

        public void ResetLives()
        {
            Lives = Mathf.Max(0, MaxLives);

            LivesChanged?.Invoke(Lives, MaxLives);
        }

        public bool TakeHit(int damage = 1)
        {
            if (damage <= 0 || IsDestroyed)
            {
                return false;
            }

            Lives = Mathf.Max(0, Lives - damage);

            GameAudio.Play(SoundEffect.Damage);

            LivesChanged?.Invoke(Lives, MaxLives);

            if (IsDestroyed == false)
            {
                return true;
            }

            Destroyed?.Invoke();

            return true;
        }
    }
}