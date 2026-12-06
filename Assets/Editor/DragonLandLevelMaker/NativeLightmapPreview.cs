using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace DragonLand.LevelMaker
{
    // Unity 5.6 rejects the 5.3 Enlighten container. Its baked color textures
    // and the renderer atlas coordinates remain usable without a new bake.
    [InitializeOnLoad] internal static class NativeLightmapPreview
    {
        static string appliedPath;
        static Scene appliedScene;
        static Texture2D[] appliedColors;
        static Texture2D[] appliedDirections;
        static LightmapsMode appliedMode;
        static string checkedScene,checkedAsset;
        static long checkedStamp;
        static readonly Dictionary<string,string[]> colorsByAsset=new Dictionary<string,string[]>();
        static readonly Dictionary<string,string[]> directionsByAsset=new Dictionary<string,string[]>();
        struct Binding{internal int index;internal Vector4 uv;}
        static readonly Dictionary<string,Dictionary<long,Binding>> bindingsByScene=new Dictionary<string,Dictionary<long,Binding>>();
        static readonly PropertyInfo Inspector=typeof(SerializedObject).GetProperty("inspectorMode",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        static readonly PropertyInfo Valid=typeof(LightingDataAsset).GetProperty("isValid",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        static NativeLightmapPreview(){SceneManager.sceneLoaded+=Loaded;}
        static void Loaded(Scene scene,LoadSceneMode mode)
        {
            if(EditorApplication.isPlaying && scene.IsValid() && scene.isLoaded)Apply(scene);
        }
        static Texture2D Texture(string guid)
        {
            // Unity marks native lightmap textures as hidden subassets. The
            // generic LoadAssetAtPath call omits them even when the GUID resolves.
            string path=AssetDatabase.GUIDToAssetPath(guid);Texture2D found=null;
            foreach(UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                Texture2D texture=asset as Texture2D;if(texture==null)continue;
                if(found!=null)throw new IOException("Native lightmap texture reference is ambiguous: "+guid);found=texture;
            }
            return found;
        }
        static string Lighting(string scene)
        {
            if(!File.Exists(Paths.Full(scene)))return null;
            Match reference=Regex.Match(File.ReadAllText(Paths.Full(scene)),@"m_LightingDataAsset:\s*\{[^}]*guid:\s*([a-fA-F0-9]{32})");
            if(!reference.Success)return null;
            string asset=AssetDatabase.GUIDToAssetPath(reference.Groups[1].Value);
            return !String.IsNullOrEmpty(asset) && File.Exists(Paths.Full(asset))?asset:null;
        }
        static string SourceScene(string scene)
        {
            ConvertedLevelCatalog.Entry provenance=ConvertedLevelCatalog.Find(scene);
            if(provenance==null && DL_LevelMakerNativeSession.Active)
            {
                string user=EditorPrefs.GetString(DL_LevelMakerNativeSession.Key+"userScene","");
                if(user.Length>0)provenance=ConvertedLevelCatalog.Find(user);
            }
            if(provenance==null)return scene;
            foreach(var original in ConvertedLevelCatalog.Entries())
                if(OriginalSceneProtection.IsOriginalScene(original.assetPath) && original.sourceContentSha256==provenance.sourceContentSha256 && original.originalFilename==provenance.originalFilename)
                    return original.assetPath;
            return scene;
        }
        static string SourceLighting(string scene){return Lighting(scene)??Lighting(SourceScene(scene));}
        static float Coordinate(string text,string axis)
        {
            Match value=Regex.Match(text,@"\b"+axis+@":\s*'?([-+0-9.eE]+)");
            if(!value.Success)throw new IOException("Native lightmap UV coordinate missing: "+axis);
            return Single.Parse(value.Groups[1].Value,CultureInfo.InvariantCulture);
        }
        static void BindRenderers(Scene scene,int maps,string lighting)
        {
            string source=SourceScene(scene.path);Dictionary<long,Binding> bindings;
            if(!bindingsByScene.TryGetValue(source,out bindings))
            {
                bindings=new Dictionary<long,Binding>();string yaml=File.ReadAllText(Paths.Full(source));
                foreach(Match item in Regex.Matches(yaml,@"(?ms)^--- !u!(?:23|137) &(-?\d+)\r?\n(.*?)(?=^--- !u!|\z)"))
                {
                    string body=item.Groups[2].Value;Match index=Regex.Match(body,@"(?m)^  m_LightmapIndex:\s*'?(\d+)");
                    if(!index.Success)continue;int n=Int32.Parse(index.Groups[1].Value);if(n<0 || n>=maps)continue;
                    Match uv=Regex.Match(body,@"(?ms)^  m_LightmapTilingOffset:[ \t]*(.*?)(?=^  m_|\z)");if(!uv.Success)throw new IOException("Native renderer lightmap UVs missing: "+item.Groups[1].Value);
                    string value=uv.Groups[1].Value;bindings.Add(Int64.Parse(item.Groups[1].Value),new Binding{index=n,uv=new Vector4(Coordinate(value,"x"),Coordinate(value,"y"),Coordinate(value,"z"),Coordinate(value,"w"))});
                }
                // Earlier conversions omitted renderer fields, but the native
                // LightingData contains parallel renderer-ID and atlas-data arrays.
                string data=File.ReadAllText(Paths.Full(lighting));
                Match records=Regex.Match(data,@"(?ms)^  m_LightmappedRendererData:\r?\n(.*?)(?=^  m_[A-Za-z]|\z)");
                Match identities=Regex.Match(data,@"(?ms)^  m_LightmappedRendererDataIDs:\r?\n(.*?)(?=^  m_[A-Za-z]|\z)");
                if(records.Success && identities.Success)
                {
                    MatchCollection rows=Regex.Matches(records.Groups[1].Value,@"(?ms)^  - (.*?)(?=^  - |\z)");
                    MatchCollection ids=Regex.Matches(identities.Groups[1].Value,@"(?ms)^  - targetObject:\s*(-?\d+)\s*\r?\n\s+targetPrefab:\s*(-?\d+)");
                    if(rows.Count!=ids.Count)throw new IOException("Native renderer lighting arrays differ: "+lighting);
                    for(int i=0;i<rows.Count;i++)
                    {
                        if(ids[i].Groups[2].Value!="0")continue;
                        long id=Int64.Parse(ids[i].Groups[1].Value);if(bindings.ContainsKey(id))continue;
                        string row=rows[i].Groups[1].Value;Match index=Regex.Match(row,@"(?m)^    lightmapIndex:\s*(\d+)");
                        if(!index.Success)throw new IOException("Native renderer atlas index missing: "+lighting);
                        int n=Int32.Parse(index.Groups[1].Value);if(n<0 || n>=maps)continue;
                        Match uv=Regex.Match(row,@"(?ms)^    lightmapST:[ \t]*(.*?)(?=^    \w+:|\z)");
                        if(!uv.Success)throw new IOException("Native renderer atlas coordinates missing: "+lighting);
                        string value=uv.Groups[1].Value;bindings.Add(id,new Binding{index=n,uv=new Vector4(Coordinate(value,"x"),Coordinate(value,"y"),Coordinate(value,"z"),Coordinate(value,"w"))});
                    }
                }
                bindingsByScene.Add(source,bindings);
            }
            if(bindings.Count==0)return;
            if(Inspector==null)throw new NotSupportedException("Unity renderer identity inspection is unavailable");
            foreach(GameObject root in scene.GetRootGameObjects())foreach(Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                SerializedObject serialized=new SerializedObject(renderer);Inspector.SetValue(serialized,InspectorMode.Debug,null);
                SerializedProperty id=serialized.FindProperty("m_LocalIdentfierInFile");
                if(id==null)throw new NotSupportedException("Unity renderer file identity is unavailable");
                Binding binding;if(bindings.TryGetValue(id.longValue,out binding)){renderer.lightmapIndex=binding.index;renderer.lightmapScaleOffset=binding.uv;}
            }
        }
        internal static int Apply(Scene scene)
        {
            if(!scene.IsValid() || !scene.isLoaded || String.IsNullOrEmpty(scene.path) || !scene.path.StartsWith("Assets/LevelMaker/",StringComparison.Ordinal))return 0;
            LightmapData[] current=LightmapSettings.lightmaps;
            // A new bake can exist before the user saves the scene reference.
            // Prefer the live active-scene asset over its older on-disk YAML.
            LightingDataAsset live=scene==SceneManager.GetActiveScene()?Lightmapping.lightingDataAsset:null;
            if(live!=null && Valid!=null && (bool)Valid.GetValue(live,null))return current.Length;
            if(appliedPath==scene.path && appliedScene==scene && appliedColors!=null && current.Length==appliedColors.Length)
            {
                bool same=LightmapSettings.lightmapsMode==appliedMode;for(int i=0;i<current.Length;i++)if(current[i].lightmapColor!=appliedColors[i] || current[i].lightmapDir!=appliedDirections[i]){same=false;break;}
                if(same)return current.Length;
            }
            long stamp=File.GetLastWriteTimeUtc(Paths.Full(scene.path)).Ticks;
            if(checkedScene!=scene.path || checkedStamp!=stamp)
            {checkedAsset=SourceLighting(scene.path);checkedScene=scene.path;checkedStamp=stamp;}
            string asset=checkedAsset;if(asset==null)return 0;
            LightingDataAsset native=AssetDatabase.LoadAssetAtPath<LightingDataAsset>(asset);
            if(native!=null && Valid!=null && (bool)Valid.GetValue(native,null))return current.Length;
            string[] guids;
            if(!colorsByAsset.TryGetValue(asset,out guids))
            {
                string text=File.ReadAllText(Paths.Full(asset));Match list=Regex.Match(text,@"(?ms)^  m_Lightmaps:\r?\n(.*?)(?=^  m_[A-Za-z]|\z)");
                var found=new List<string>();var directions=new List<string>();if(list.Success)foreach(Match item in Regex.Matches(list.Groups[1].Value,@"(?ms)^  - m_Lightmap:[ \t]*(.*?)(?=^  - m_Lightmap:|\z)"))
                {
                    string row=item.Groups[1].Value;int split=row.IndexOf("m_IndirectLightmap:",StringComparison.Ordinal);
                    Match guid=Regex.Match(split<0?row:row.Substring(0,split),@"guid:\s*([a-fA-F0-9]{32})");
                    if(!guid.Success)throw new IOException("Native baked lightmap reference is missing: "+asset);
                    found.Add(guid.Groups[1].Value);
                    Match direction=split<0?Match.Empty:Regex.Match(row.Substring(split),@"guid:\s*([a-fA-F0-9]{32})");directions.Add(direction.Success?direction.Groups[1].Value:"");
                }
                guids=found.ToArray();colorsByAsset.Add(asset,guids);directionsByAsset.Add(asset,directions.ToArray());
            }
            if(guids.Length==0)return 0;
            var maps=new LightmapData[guids.Length];var colors=new Texture2D[guids.Length];var directional=new Texture2D[guids.Length];
            for(int i=0;i<guids.Length;i++)
            {
                colors[i]=Texture(guids[i]);
                if(colors[i]==null)throw new IOException("Native baked lightmap texture is missing: "+guids[i]);
                string direction=directionsByAsset[asset][i];if(direction.Length>0)
                {
                    directional[i]=Texture(direction);
                    if(directional[i]==null)throw new IOException("Native direction lightmap texture is missing: "+direction);
                }
                maps[i]=new LightmapData{lightmapColor=colors[i],lightmapDir=directional[i]};
            }
            string yaml=File.ReadAllText(Paths.Full(scene.path));Match mode=Regex.Match(yaml,@"m_LightmapsMode:\s*(\d+)");
            LightmapsMode selected=mode.Success && mode.Groups[1].Value=="1"?LightmapsMode.CombinedDirectional:LightmapsMode.NonDirectional;
            if(selected==LightmapsMode.CombinedDirectional)foreach(Texture2D direction in directional)if(direction==null)throw new IOException("Directional legacy lightmap has no direction atlas: "+asset);
            LightmapSettings.lightmapsMode=selected;LightmapSettings.lightmaps=maps;
            BindRenderers(scene,maps.Length,asset);
            appliedPath=scene.path;appliedScene=scene;appliedColors=colors;appliedDirections=directional;appliedMode=selected;return maps.Length;
        }
    }
}
