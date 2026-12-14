using UnityEngine.SceneManagement;

namespace TankVsMonsters.Levels
{
    public static class LevelCatalogIndex
    {
        private static LevelCatalog s_catalog;

        public static LevelCatalog Catalog
        {
            get => s_catalog;
            set => s_catalog = value;
        }

        public static int CurrentLevelIndex
        {
            get
            {
                if (s_catalog == null)
                {
                    return -1;
                }

                return s_catalog.GetLevelIndex(SceneManager.GetActiveScene().name);
            }
        }
    }
}