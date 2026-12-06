using UnityEditor;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    [InitializeOnLoad]
    internal static class ReleasePlayGuard
    {
        static ReleasePlayGuard()
        {
            EditorApplication.playmodeStateChanged += CheckPlay;
        }

        static void CheckPlay()
        {
            if (EditorApplication.isPlaying || !EditorApplication.isPlayingOrWillChangePlaymode ||
                DL_LocalGameplayData.Active) return;
            EditorApplication.isPlaying = false;
            Debug.LogWarning("Open Level Maker > Open Level Maker and use Play Level. Ordinary client startup is disabled in this offline authoring project.");
        }
    }
}
