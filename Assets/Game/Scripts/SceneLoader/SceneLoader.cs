using UnityEngine;

public static class SceneLoader
{
    public static void Load(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
            return;

        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}