using TankVsMonsters.Enums;
using TankVsMonsters.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.Localization
{
    [DisallowMultipleComponent]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string _englishText;
        [SerializeField] private string _turkishText;

        private TMP_Text _label;
        private Text _legacyLabel;
        private string _russianText;

        private void Awake()
        {
            _label = GetComponent<TMP_Text>();
            _legacyLabel = GetComponent<Text>();

            if (_label != null)
            {
                _russianText = _label.text;
            }
            else if (_legacyLabel != null)
            {
                _russianText = _legacyLabel.text;
            }
        }

        private void OnEnable()
        {
            GameSettings.Instance.LanguageChanged += OnLanguageChanged;

            OnLanguageChanged(GameSettings.Instance.Language);
        }

        private void OnDisable()
        {
            GameSettings.Instance.LanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged(Language language)
        {
            string translation = language.GetTranslation(_englishText, _russianText, _turkishText);

            if (_label != null)
            {
                _label.text = translation;
            }
            else if (_legacyLabel != null)
            {
                _legacyLabel.text = translation;
            }
        }
    }
}