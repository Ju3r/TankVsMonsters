using TankVsMonsters.Core;
using UnityEngine;

namespace TankVsMonsters.Progress
{
    public static class PlayerProgress
    {
        private const string HighestUnlockedLevelKey = "Progress_HighestUnlockedLevel";
        private const string LevelStarsKeyPrefix = "Progress_LevelStars_";
        private const int FirstLevelIndex = 0;

        public static int HighestUnlockedLevel
        {
            get => Mathf.Max(FirstLevelIndex, PlayerPrefs.GetInt(HighestUnlockedLevelKey, FirstLevelIndex));
            private set => PlayerPrefs.SetInt(HighestUnlockedLevelKey, Mathf.Max(FirstLevelIndex, value));
        }

        public static bool IsUnlocked(int levelIndex)
        {
            return levelIndex >= FirstLevelIndex && levelIndex <= HighestUnlockedLevel;
        }

        public static int GetStars(int levelIndex)
        {
            if (levelIndex < FirstLevelIndex)
            {
                return 0;
            }

            return Mathf.Clamp(PlayerPrefs.GetInt(LevelStarsKeyPrefix + levelIndex, 0), 0, GameplayRules.MaxStars);
        }

        public static void RecordLevelResult(int levelIndex, int stars)
        {
            if (levelIndex < FirstLevelIndex)
            {
                return;
            }

            int clampedStars = Mathf.Clamp(stars, 0, GameplayRules.MaxStars);

            PlayerPrefs.SetInt(LevelStarsKeyPrefix + levelIndex, Mathf.Max(GetStars(levelIndex), clampedStars));
            HighestUnlockedLevel = Mathf.Max(HighestUnlockedLevel, levelIndex + 1);

            PlayerPrefs.Save();
        }

        public static void ResetProgress(int levelCount)
        {
            HighestUnlockedLevel = FirstLevelIndex;

            for (int i = FirstLevelIndex; i < levelCount; i++)
            {
                PlayerPrefs.DeleteKey(LevelStarsKeyPrefix + i);
            }

            PlayerPrefs.Save();
        }
    }
}