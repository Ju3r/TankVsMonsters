#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using UnityEngine;

namespace TankVsMonsters.UI
{
    internal sealed class StudioLoading : MonoBehaviour
    {
        [DllImport("__Internal")] private static extern void StudioMenuReady();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
            new GameObject(nameof(StudioLoading)).AddComponent<StudioLoading>();
        }

        private System.Collections.IEnumerator Start()
        {
            yield return new WaitForEndOfFrame();
            StudioMenuReady();
            Destroy(gameObject);
        }
    }
}
#endif
