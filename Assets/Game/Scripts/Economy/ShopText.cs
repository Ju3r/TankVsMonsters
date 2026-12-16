using TankVsMonsters.Localization;
using TankVsMonsters.Settings;

namespace TankVsMonsters.Economy
{
    public static class ShopText
    {
        public static string Localize(string english, string russian, string turkish)
        {
            return GameSettings.Instance.Language.GetTranslation(english, russian, turkish);
        }

        public static string NoReward => Localize("No reward. Try again", "Без награды. Повторить?", "Ödül yok. Tekrar dene");
        public static string Unavailable => Localize("Unavailable", "Недоступно", "Kullanılamıyor");
    }
}