using UnityEngine;

// Explicit references keep PC shader implementations in builds and distinguish them
// from mobile shader objects with the same name loaded from original bundles.
public sealed class DL_OriginalShaderLibrary : ScriptableObject
{
    public Shader[] Shaders;
}
