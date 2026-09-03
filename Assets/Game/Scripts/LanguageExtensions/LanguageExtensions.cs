using UnityEngine;

public static class LanguageExtensions
{
    private const string EnglishLanguageText = "ENGLISH";
    private const string RussianLanguageText = "RUSSIAN";

    public static SystemLanguage ToSystemLanguage(this Language language)
    {
        return language switch
        {
            Language.English => SystemLanguage.English,
            Language.Russian => SystemLanguage.Russian,
            _ => SystemLanguage.English
        };
    }

    public static string GetDisplayName(this Language language)
    {
        return language switch
        {
            Language.English => EnglishLanguageText,
            Language.Russian => RussianLanguageText,
            _ => EnglishLanguageText
        };
    }
}