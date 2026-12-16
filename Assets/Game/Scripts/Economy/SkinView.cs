using UnityEngine;

namespace TankVsMonsters.Economy
{
    public class SkinView : MonoBehaviour
    {
        [SerializeField] private bool _isMonster;
        [SerializeField] private GameObject[] _variants;

        private void OnEnable()
        {
            GameWallet.Changed += Refresh;

            Refresh();
        }

        private void OnDisable()
        {
            GameWallet.Changed -= Refresh;
        }

        private void Refresh()
        {
            int selected = GameWallet.Instance.SelectedSkin(_isMonster);

            for (int i = 0; i < _variants.Length; i++)
            {
                _variants[i].SetActive(selected == i + 1);
            }
        }
    }
}