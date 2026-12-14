using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI
{
    public class StarRatingView : MonoBehaviour
    {
        [SerializeField] private Image[] _stars;
        [SerializeField] private Sprite _filledSprite;
        [SerializeField] private Sprite _emptySprite;

        public void Set(int filledCount)
        {
            if (_stars == null)
            {
                return;
            }

            int clampedCount = Mathf.Clamp(filledCount, 0, _stars.Length);

            for (int i = 0; i < _stars.Length; i++)
            {
                if (_stars[i] == null)
                {
                    continue;
                }

                _stars[i].sprite = i < clampedCount ? _filledSprite : _emptySprite;
            }
        }

        public void Activate()
        {
            gameObject.SetActive(true);
        }
    }
}