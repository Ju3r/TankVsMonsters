using UnityEngine;

namespace TankVsMonsters.UI.Panels
{
    public class UIPanel : MonoBehaviour
    {
        public bool IsVisible => isActiveAndEnabled;

        public void Show()
        {
            gameObject.SetActive(true);

            OnShown();
        }

        public void Hide()
        {
            OnHidden();

            gameObject.SetActive(false);
        }

        protected virtual void OnShown()
        {
        }

        protected virtual void OnHidden()
        {
        }
    }
}