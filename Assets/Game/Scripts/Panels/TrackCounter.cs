using TankVsMonsters.Economy;
using TankVsMonsters.Tanks;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    public class TrackCounter : MonoBehaviour
    {
        [SerializeField] private TankTrack _track;
        [SerializeField] private Text _label;
        [SerializeField] private Color _availableColor = Color.white;
        [SerializeField] private Color _fullColor = new(1f, 0.62f, 0.2f);

        public int Count => _track.Count;

        private void OnEnable()
        {
            _track.CountChanged += OnCountChanged;

            OnCountChanged(_track.Count);
        }

        private void OnDisable()
        {
            _track.CountChanged -= OnCountChanged;
        }

        public void ShowSpeedUp()
        {
            Text message = Instantiate(_label, transform.parent);
            RectTransform panel = message.rectTransform;
            panel.anchorMin = new Vector2(0.5f, 0.8f);
            panel.anchorMax = panel.anchorMin;
            panel.anchoredPosition = Vector2.zero;
            panel.sizeDelta = new Vector2(780f, 100f);

            message.text = ShopText.Localize("Belts empty! Monsters speed up!",
                "Ленты пусты! Монстры ускоряются!", "Bantlar boş! Canavarlar hızlanıyor!");
            message.color = Color.white;
            message.raycastTarget = false;
            message.fontSize = 58;
            message.resizeTextForBestFit = true;
            message.resizeTextMinSize = 24;
            message.resizeTextMaxSize = 58;

            Outline outline = message.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.04f, 0.14f, 0.24f);
            outline.effectDistance = new Vector2(4f, -4f);

            Destroy(message.gameObject, 1f);
        }

        private void OnCountChanged(int count)
        {
            _label.text = $"{count}/{TankTrack.Capacity}";
            _label.color = count >= TankTrack.Capacity ? _fullColor : _availableColor;
        }
    }
}