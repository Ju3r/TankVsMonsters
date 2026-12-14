using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TankVsMonsters.Audio
{
    [DisallowMultipleComponent]
    public class ButtonSound : MonoBehaviour, IPointerDownHandler
    {
        private Selectable _selectable;

        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_selectable != null && _selectable.IsInteractable())
            {
                GameAudio.Play(SoundEffect.Click);
            }
        }
    }
}