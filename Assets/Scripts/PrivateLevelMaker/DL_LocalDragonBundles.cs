#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

// Exact prefixes and versions extracted from the original GameData at edit time.
// Qualified names retain their identity; unrelated assets use the existing lookup.
public static class DL_LocalDragonBundles
{
    [Serializable] public class Bundle { public string name,prefix; public int version; }
    [Serializable] public class Profile { public Bundle[] bundles; }
    static Dictionary<string,string> routes;
    public static string QualifiedName(string requested)
    {
        if (String.IsNullOrEmpty(requested) || requested.IndexOf('/')>=0 || requested.IndexOf('\\')>=0) return requested;
        if (routes==null)
        {
            TextAsset resource=Resources.Load<TextAsset>("LevelMakerDragonBundles");
            if (resource==null) throw new InvalidOperationException("Verified dragon bundle routing is missing.");
            Profile profile=JsonUtility.FromJson<Profile>(resource.text);
            if (profile==null || profile.bundles==null) throw new InvalidDataException("Invalid dragon bundle routing.");
            routes=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            foreach(Bundle bundle in profile.bundles)
                routes.Add(bundle.name,bundle.prefix.Trim('/')+"/v"+bundle.version+"/"+bundle.name+".assetBundle");
        }
        string qualified;
        return routes.TryGetValue(Path.GetFileNameWithoutExtension(requested),out qualified) ? qualified : requested;
    }
}
#endif
