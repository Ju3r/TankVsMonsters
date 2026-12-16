using System;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    public class ShopItemView : MonoBehaviour
    {
        [SerializeField] private Image _preview;
        [SerializeField] private Text _title;
        [SerializeField] private Text _description;
        [SerializeField] private Text _label;
        [SerializeField] private Button _button;
        [SerializeField] private GameObject _coin;
        [SerializeField] private RectTransform _caption;

        public event Action<ShopItemView> Clicked;

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClicked);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClicked);
        }

        public void Set(Sprite sprite, string title, string description, string label, bool coin, bool available)
        {
            _preview.sprite = sprite;
            _title.text = title;
            _description.text = description;
            _label.text = label;
            _coin.SetActive(coin);
            _caption.anchoredPosition = new Vector2(coin ? 26f : 0f, 5f);
            _caption.sizeDelta = new Vector2(coin ? 130f : 201f, 75f);
            _button.interactable = available;
        }

        private void OnClicked()
        {
            Clicked?.Invoke(this);
        }
    }
}