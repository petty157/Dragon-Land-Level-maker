using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragonLand.LevelMaker
{
    // Private native-data integration. Never initializes the client or imports plugins.
    public static class ConvertedLevelCatalog
    {
        [Serializable] public class Entry
        {
            public string availability, externalScenePath;
            public string assetPath, originalFilename, category, sourcePlatform, sourceVersion,
                originalBundlePath, sourceContentSha256, sceneSha256, fidelity, fidelityReport;
            public bool unityValidated, unityOpened, runtimeVerified, visualVerified, dependenciesResolved;
            public int reusedAssets;
            public int geometryVersion;
        }
        [Serializable] public class FileEntry { public string source, destination, sha256; public long bytes; }
        [Serializable] public class Binding { public string path, guid, metaSha256, sha256; }
        [Serializable] public class Plan { public string targetProject, sourceProject, createdUtc; public FileEntry[] files; public Entry[] entries; public Binding[] bindings; }
        [Serializable] public class Registry { public Entry[] entries; }
        static string RegistryPath { get { return Path.Combine(Paths.Work,"ConvertedLevels/registry.json"); } }
        const string Imported="Assets/LevelMaker/RecoveredOriginal/Scenes/Converted/";
        const string Shared="Assets/LevelMaker/ConvertedAssets/";
        const string NativeScenes="Assets/LevelMaker/ConvertedLevels/";
        static DateTime registryModified;
        static Entry[] cachedEntries;
        static Dictionary<string,Entry> cachedByPath;
        static DateTime availableModified;
        static long availableBytes;
        static Entry[] cachedAvailable;

        public static Entry[] Entries()
        {
            if(!File.Exists(RegistryPath)) return new Entry[0];
            DateTime modified=File.GetLastWriteTimeUtc(RegistryPath);
            if(cachedEntries!=null && modified==registryModified) return cachedEntries;
            Registry data=JsonUtility.FromJson<Registry>(File.ReadAllText(RegistryPath));
            registryModified=modified; cachedEntries=data.entries ?? new Entry[0];
            cachedByPath=new Dictionary<string,Entry>(); foreach(Entry entry in cachedEntries) cachedByPath[entry.assetPath]=entry;
            return cachedEntries;
        }
        public static Entry Find(string scene)
        {
            Entries(); Entry found;
            if(cachedByPath!=null && cachedByPath.TryGetValue(scene,out found)) return found;
            string sidecar=Paths.Full(scene+".conversion.json");
            return File.Exists(sidecar) ? JsonUtility.FromJson<Entry>(File.ReadAllText(sidecar)) : null;
        }
        public static Entry[] AvailableConversions()
        {
            string path=Path.Combine(Paths.Work,"ConvertedLevels/available.json");
            if(!File.Exists(path)) return new Entry[0];
            FileInfo info=new FileInfo(path);
            if(cachedAvailable!=null && info.LastWriteTimeUtc==availableModified && info.Length==availableBytes) return cachedAvailable;
            Registry data=JsonUtility.FromJson<Registry>(File.ReadAllText(path));
            availableModified=info.LastWriteTimeUtc; availableBytes=info.Length;
            cachedAvailable=data.entries ?? new Entry[0]; return cachedAvailable;
        }
        public static string Status(Entry entry)
        {
            if(entry==null) return "";
            return entry.sourcePlatform+" / "+entry.sourceVersion+" / "+entry.fidelity+
                (entry.unityValidated ? " / Unity validated" : " / Unity validation pending")+
                (entry.runtimeVerified ? " / runtime tested" : " / runtime unverified");
        }
        static void Backup(string full)
        {
            if(!File.Exists(full)) return;
            string dest=Path.Combine(Paths.Work,"Backups/ConversionIntegration/"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fffffff")+"/"+Path.GetFileName(full));
            Paths.NoLinks(dest); Directory.CreateDirectory(Path.GetDirectoryName(dest)); File.Copy(full,dest,false);
        }
        static void WriteRegistry(Entry[] entries)
        {
            Backup(RegistryPath); Directory.CreateDirectory(Path.GetDirectoryName(RegistryPath));
            File.WriteAllText(RegistryPath,JsonUtility.ToJson(new Registry { entries=entries },true));
        }
        static bool RecoveredProceduralObject(string source)
        {
            using(StreamReader reader=new StreamReader(source))
            {
                string first=reader.ReadLine();
                if(first==null || !first.StartsWith("%YAML",StringComparison.Ordinal)) return false;
                string line;
                while((line=reader.ReadLine())!=null)
                    if(line.StartsWith("--- !u!185 ",StringComparison.Ordinal) || line.StartsWith("--- !u!186 ",StringComparison.Ordinal)) return true;
            }
            return false;
        }
        [MenuItem("Level Maker/Conversions/Import dependency-checked native plan")]
        public static void ImportPlanMenu()
        {
            string path=EditorUtility.OpenFilePanel("Import native scene plan",Path.GetDirectoryName(Paths.Project),"json");
            if(!String.IsNullOrEmpty(path)) ImportPlan(path);
        }
        public static void ImportPlan(string path)
        {
            Paths.AssertProject();
            if(Application.unityVersion!="5.6.7f1" || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new InvalidOperationException("Wait for Unity 5.6.7f1 imports/compilation and stop Play before importing.");
            Plan plan=JsonUtility.FromJson<Plan>(File.ReadAllText(path));
            if(!String.Equals(Path.GetFullPath(plan.targetProject),Path.GetFullPath(Paths.Project),StringComparison.OrdinalIgnoreCase)) throw new IOException("Import plan belongs to another project.");
            string sourceProject=Path.GetFullPath(Path.Combine(Paths.Project,Path.GetFileName(Paths.Project)=="ValidationPrivateTest" ? "../Project" : "../DragonLandBatchConversion/Project"));
            if(!String.Equals(Path.GetFullPath(plan.sourceProject),sourceProject,StringComparison.OrdinalIgnoreCase)) throw new IOException("Import source must be the existing private conversion Project.");
            if(plan.bindings==null) throw new IOException("Regenerate the dependency plan with current GUID bindings before importing.");
            foreach(Binding binding in plan.bindings)
            {
                string full=Paths.Full(binding.path); Paths.NoLinks(full);
                if(!Paths.Inside(full,Application.dataPath) || AssetDatabase.GUIDToAssetPath(binding.guid)!=binding.path ||
                    !File.Exists(full+".meta") || Export.Hash(full+".meta")!=binding.metaSha256 ||
                    (!String.IsNullOrEmpty(binding.sha256) && (!File.Exists(full) || Export.Hash(full)!=binding.sha256)))
                    throw new IOException("Existing GUID/dependency changed since planning; regenerate the plan: "+binding.path);
            }
            foreach(FileEntry file in plan.files)
            {
                if(!file.destination.StartsWith(Imported,StringComparison.Ordinal) && !file.destination.StartsWith(Shared,StringComparison.Ordinal) && !file.destination.StartsWith(NativeScenes,StringComparison.Ordinal))
                    throw new IOException("Only converted native assets/scenes may be imported.");
                string target=Paths.Full(file.destination); Paths.NoLinks(target);
                if((!Paths.Inside(target,Paths.Full(Imported)) && !Paths.Inside(target,Paths.Full(Shared)) && !Paths.Inside(target,Paths.Full(NativeScenes))) || File.Exists(target)) throw new IOException("Import refuses existing/outside destination: "+file.destination);
                if(!Paths.Inside(file.source,Path.Combine(sourceProject,"Assets/LevelMaker")) || Export.Hash(file.source)!=file.sha256)
                    throw new IOException("Source outside native data or changed: "+file.source);
                string extension=Path.GetExtension(file.source).ToLowerInvariant();
                if(extension==".cs" || extension==".dll" || extension==".apk" || extension==".assetbundle") throw new IOException("Private source/plugin/bundle import is forbidden.");
                // Standalone recovered procedural objects preceded the native boot crash.
                // Refuse the whole plan before writes until genuine Substance recovery is validated.
                if(extension!=".meta" && RecoveredProceduralObject(file.source))
                    throw new IOException("Recovered procedural material/texture is quarantined pending source recovery and Unity validation: "+file.source);
                if(extension==".meta")
                {
                    System.Text.RegularExpressions.Match guid=System.Text.RegularExpressions.Regex.Match(File.ReadAllText(file.source),@"(?m)^guid: ([a-fA-F0-9]{32})\s*$");
                    if(!guid.Success || !String.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(guid.Groups[1].Value)))
                        throw new IOException("New asset GUID is missing or already occupied; regenerate the plan: "+file.destination);
                }
            }
            Dictionary<string,Entry> merged=new Dictionary<string,Entry>();
            foreach(Entry entry in Entries()) merged[entry.assetPath]=entry;
            foreach(Entry entry in plan.entries)
            {
                if(Path.GetFileName(entry.assetPath)!=entry.originalFilename.Substring(0,entry.originalFilename.Length-12)+".unity")
                    throw new IOException("Original scene basename mismatch.");
                merged[entry.assetPath]=entry;
            }
            AssetDatabase.StartAssetEditing();
            try
            {
                // All preflight checks finish before the first write; existing assets stay untouched.
                foreach(FileEntry file in plan.files)
                {
                    string target=Paths.Full(file.destination); Directory.CreateDirectory(Path.GetDirectoryName(target));
                    File.Copy(file.source,target,false);
                }
                WriteRegistry(new List<Entry>(merged.Values).ToArray());
            }
            finally { AssetDatabase.StopAssetEditing(); }
            AssetDatabase.Refresh();
            Debug.Log("[Level Maker] Imported "+plan.entries.Length+" native scene registrations; original files/plugins untouched.");
        }
        public static string CreateEditableCopy(string source)
        {
            using (new EditorOperation("Preparing editing copy", "Copying the original level safely...")) { return CreateEditableCopyCore(source); }
        }
        private static string CreateEditableCopyCore(string source)
        {
            Entry provenance=Find(source);
            if(provenance==null) throw new IOException("Selected scene has no conversion provenance.");
            string folder=Paths.UserLevels+"/Converted/"+provenance.sourceContentSha256.Substring(0,12)+"/"+Guid.NewGuid().ToString("N").Substring(0,12);
            string target=folder+"/"+Path.GetFileName(source);
            return CopyCurrent(target,provenance);
        }
        static string CopyCurrent(string target,Entry provenance)
        {
            Paths.AssertProject(); Paths.NoLinks(Paths.Full(target));
            if(!Paths.UserScene(target) || File.Exists(Paths.Full(target)) || File.Exists(Paths.Full(target+".meta")))
                throw new IOException("Choose a fresh user scene directory.");
            Scene scene=SceneManager.GetActiveScene();
            if(!scene.IsValid() || !scene.isLoaded || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Open a native scene outside Play first.");
            Directory.CreateDirectory(Path.GetDirectoryName(Paths.Full(target)));
            if(!EditorSceneManager.SaveScene(scene,target,true)) throw new IOException("Unity could not save native editable copy.");
            EditorOperation.Report("Preparing geometry and lighting references...", .45f);
            ConvertedGeometryRepair.RepairFile(target,provenance);
            Scenes.CloneLighting(target);
            Entry entry=JsonUtility.FromJson<Entry>(JsonUtility.ToJson(provenance)); entry.assetPath=target;
            entry.geometryVersion=1;
            entry.unityValidated=false; entry.runtimeVerified=false; entry.visualVerified=false;
            Paths.WriteNew(Paths.Full(target+".conversion.json"),JsonUtility.ToJson(entry,true));
            EditorOperation.Report("Loading your editable copy...", .8f);
            AssetDatabase.Refresh(); EditorSceneManager.OpenScene(target,OpenSceneMode.Single);
            Scenes.WakeGameplayContainers(); EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            return target;
        }
    }
}
