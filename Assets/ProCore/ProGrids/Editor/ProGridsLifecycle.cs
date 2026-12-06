using UnityEngine;

namespace UnityEditor.ProGrids
{
    // OnDisable runs while Unity is still available, including before script
    // reloads and editor shutdown. A managed finalizer runs too late and can
    // crash Unity 5.6 with "MonoManager is NULL".
    internal sealed class ProGridsLifecycle : ScriptableObject
    {
        static ProGridsLifecycle instance;

        internal static void EnsureExists()
        {
            if (instance != null) return;
            ProGridsLifecycle[] existing = Resources.FindObjectsOfTypeAll<ProGridsLifecycle>();
            instance = existing.Length > 0 ? existing[0] : CreateInstance<ProGridsLifecycle>();
            instance.hideFlags = HideFlags.HideAndDontSave;
        }

        void OnDisable()
        {
            ProGridsEditor.DestroyIfEnabled();
        }
    }
}
