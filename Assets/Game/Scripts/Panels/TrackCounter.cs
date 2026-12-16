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

        private void OnEnable()
        {
            _track.CountChanged += OnCountChanged;

            OnCountChanged(_track.Count);
        }

        private void OnDisable()
        {
            _track.CountChanged -= OnCountChanged;
        }

        private void OnCountChanged(int count)
        {
            _label.text = $"{count}/{TankTrack.Capacity}";
            _label.color = count >= TankTrack.Capacity ? _fullColor : _availableColor;
        }
    }
}