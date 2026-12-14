using UnityEngine;
using UnityEngine.SceneManagement;

namespace TankVsMonsters.Navigation
{
    public static class SceneLoader
    {
        public static void Load(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                return;
            }

            Time.timeScale = 1f;

            SceneManager.LoadScene(sceneName);
        }
    }
}