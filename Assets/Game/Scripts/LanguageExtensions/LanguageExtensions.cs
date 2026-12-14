using TankVsMonsters.Enums;
using UnityEngine;

namespace TankVsMonsters.Localization
{
    public static class LanguageExtensions
    {
        private const string EnglishLanguageText = "ENGLISH";
        private const string RussianLanguageText = "RUSSIAN";
        private const string TurkishLanguageText = "TURKISH";

        public static SystemLanguage ToSystemLanguage(this Language language)
        {
            return language switch
            {
                Language.English => SystemLanguage.English,
                Language.Russian => SystemLanguage.Russian,
                Language.Turkish => SystemLanguage.Turkish,
                _ => SystemLanguage.English
            };
        }

        public static string GetDisplayName(this Language language)
        {
            return language switch
            {
                Language.English => EnglishLanguageText,
                Language.Russian => RussianLanguageText,
                Language.Turkish => TurkishLanguageText,
                _ => EnglishLanguageText
            };
        }

        public static string GetTranslation(this Language language, string english, string russian, string turkish)
        {
            string translation = language switch
            {
                Language.Russian => russian,
                Language.Turkish => turkish,
                _ => english
            };

            return string.IsNullOrEmpty(translation) ? russian : translation;
        }
    }
}