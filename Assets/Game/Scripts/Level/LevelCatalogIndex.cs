using UnityEngine.SceneManagement;

public static class LevelCatalogIndex
{
    private static LevelCatalog _catalog;

    public static LevelCatalog Catalog
    {
        get => _catalog;
        set => _catalog = value;
    }

    public static int CurrentLevelIndex
    {
        get
        {
            if (_catalog == null)
                return -1;

            return _catalog.GetLevelIndex(SceneManager.GetActiveScene().name);
        }
    }
}