using UnityEngine;
// A free level uses the genuine normal-adventure context without renaming a source level.
public sealed class DL_LevelMakerLevel : MonoBehaviour
{
    [HideInInspector] public int setupVersion, groundGeometryVersion;
    public int preferredDragonId = -1;
    public string title = "My level";
    [HideInInspector] public string levelId;
    [HideInInspector] public string contextSceneName = "ep1_adventure_ibelieveicanfly";
    [HideInInspector] public GameObject waterPrefab;
    [HideInInspector] public string waterAppearance;
    [HideInInspector] public string groundAppearance = "ground_ep1";
    [HideInInspector] public Transform water;
}
