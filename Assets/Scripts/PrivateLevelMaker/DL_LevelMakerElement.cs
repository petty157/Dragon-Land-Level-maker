using UnityEngine;
// Authoring identity only. Native gameplay components remain on the same object.
public sealed class DL_LevelMakerElement : MonoBehaviour
{
    [HideInInspector] public string elementId;
    [HideInInspector] public string appearanceId;
    [HideInInspector] public int orientationVersion;
}
