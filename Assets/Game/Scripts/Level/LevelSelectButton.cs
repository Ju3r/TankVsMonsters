using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button), typeof(StarRatingView))]
public class LevelSelectButton : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameLabel;
    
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

        if (_starRatingView != null)
            _starRatingView.Set(isUnlocked ? stars : 0);
    }

    private void OnClicked()
    {
        _clicked?.Invoke(this);
    }
}