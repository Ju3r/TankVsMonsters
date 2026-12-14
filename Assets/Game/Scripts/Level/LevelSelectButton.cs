using System;
using TankVsMonsters.Levels;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button), typeof(StarRatingView))]
    public class LevelSelectButton : MonoBehaviour
    {
        [SerializeField] private Text _nameLabel;
        [SerializeField] private Image _portrait;
        [SerializeField] private Sprite[] _portraits;
        [SerializeField] private GameObject _lock;
        [SerializeField] private GameObject _play;

        private Button _button;
        private StarRatingView _starRatingView;

        private Action<LevelSelectButton> _clicked;

        private int _levelIndex;

        public int LevelIndex => _levelIndex;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _starRatingView = GetComponent<StarRatingView>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClicked);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClicked);
        }

        public void Setup(Action<LevelSelectButton> onClicked)
        {
            _clicked = onClicked;
        }

        public void Set(int levelIndex, LevelDescriptor level, int stars, bool isUnlocked)
        {
            _levelIndex = levelIndex;

            _button.interactable = isUnlocked && level != null && level.IsPlayable;

            _nameLabel.text = level != null ? level.LevelName : string.Empty;

            _lock.SetActive(_button.interactable == false);
            _play.SetActive(_button.interactable);

            if (_portraits.Length > 0)
            {
                _portrait.sprite = _portraits[levelIndex % _portraits.Length];
            }

            if (_starRatingView != null)
            {
                _starRatingView.Set(isUnlocked ? stars : 0);
            }
        }

        private void OnClicked()
        {
            _clicked?.Invoke(this);
        }
    }
}