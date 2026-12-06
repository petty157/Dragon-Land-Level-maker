using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace DragonLand.BatchConversion
{
    // Private build tool. No GameData, service startup, UI or original bundles.
    public static class PlatformBundleBuild
    {
        [Serializable] public class Input { public string path; public string sha256; }
        [Serializable] public class Receipt
        {
            public string unityVersion, target, scene, originalBundleFilename, bundleSha256;
            public Input[] dependencies;
            public string[] containedScenes;
            public bool buildSucceeded, editorBundleHeaderReloaded, gameplayVerified, deviceRuntimeVerified;
        }
        public static BuildTarget Target(string value)
        {
            if(String.IsNullOrEmpty(value) || value=="Windows" || value=="StandaloneWindows") return BuildTarget.StandaloneWindows;
            if(value=="Android") return BuildTarget.Android;
            if(value=="iOS") return BuildTarget.iOS;
            throw new NotSupportedException("Supported bundle targets: Windows, Android, iOS.");
        }
        static string Module(BuildTarget target)
        {
            if(target==BuildTarget.Android) return "AndroidPlayer";
            if(target==BuildTarget.iOS) return "iOSSupport";
            if(target==BuildTarget.StandaloneWindows || target==BuildTarget.StandaloneWindows64) return "WindowsStandaloneSupport";
            throw new NotSupportedException(target.ToString());
        }
        static string Hash(string path)
        {
            using(SHA256 hash=SHA256.Create()) using(FileStream input=File.OpenRead(path))
                return BitConverter.ToString(hash.ComputeHash(input)).Replace("-", "").ToLowerInvariant();
        }
        public static void Build(string scene, string directory, string originalFilename, BuildTarget target)
        {
            if(Application.unityVersion!="5.6.7f1") throw new InvalidOperationException("Use Unity 5.6.7f1.");
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play before exporting.");
            if(!Directory.Exists(Path.Combine(EditorApplication.applicationContentsPath,"PlaybackEngines/"+Module(target))))
                throw new NotSupportedException("Unity 5.6.7f1 platform module is not installed: "+Module(target));
            if(!scene.StartsWith("Assets/LevelMaker/ConvertedLevels/",StringComparison.Ordinal) &&
                !scene.StartsWith("Assets/LevelMaker/RecoveredOriginal/Scenes/Converted/",StringComparison.Ordinal) &&
                !scene.StartsWith("Assets/LevelMaker/UserLevels/Converted/",StringComparison.Ordinal))
                throw new InvalidOperationException("Export requires a manifest-backed converted scene.");
            if(Path.GetFileName(originalFilename)!=originalFilename || !originalFilename.EndsWith(".assetBundle",StringComparison.Ordinal) ||
                Path.GetFileName(scene)!=originalFilename.Substring(0,originalFilename.Length-12)+".unity")
                throw new InvalidOperationException("Original bundle filename and scene basename must match exactly.");
            if(Directory.Exists(directory)) throw new IOException("Export directory already exists; refusing overwrite.");
            List<Input> inputs=new List<Input>();
            string project=Path.GetFullPath(Path.Combine(Application.dataPath,".."));
            foreach(string dependency in AssetDatabase.GetDependencies(new string[] { scene }))
            {
                if(dependency.EndsWith(".assetBundle",StringComparison.OrdinalIgnoreCase) || dependency.EndsWith(".apk",StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("A rebuilt scene cannot depend on an original bundle/APK: "+dependency);
                string full=Path.GetFullPath(Path.Combine(project,dependency));
                if(File.Exists(full)) inputs.Add(new Input { path=dependency,sha256=Hash(full) });
                if(File.Exists(full+".meta")) inputs.Add(new Input { path=dependency+".meta",sha256=Hash(full+".meta") });
            }
            Directory.CreateDirectory(directory);
            Receipt receipt=new Receipt { unityVersion=Application.unityVersion,target=target.ToString(),scene=scene,
                originalBundleFilename=originalFilename,dependencies=inputs.ToArray() };
            File.WriteAllText(Path.Combine(directory,"build-inputs.json"),JsonUtility.ToJson(receipt,true));
            AssetBundleBuild build=new AssetBundleBuild { assetBundleName=originalFilename,assetNames=new string[] { scene } };
            AssetBundleManifest manifest=BuildPipeline.BuildAssetBundles(directory,new AssetBundleBuild[] { build },BuildAssetBundleOptions.UncompressedAssetBundle,target);
            if(manifest==null) throw new InvalidOperationException("Unity AssetBundle build failed; inspect the Console.");
            string exact=Path.Combine(directory,originalFilename);
            foreach(string produced in Directory.GetFiles(directory))
            {
                if(!String.Equals(Path.GetFileName(produced),originalFilename,StringComparison.OrdinalIgnoreCase)) continue;
                if(!String.Equals(Path.GetFileName(produced),originalFilename,StringComparison.Ordinal))
                {
                    string temporary=produced+".filename-case-tmp";
                    if(File.Exists(temporary)) throw new IOException("Temporary filename collision.");
                    File.Move(produced,temporary); File.Move(temporary,exact);
                    if(File.Exists(produced+".manifest")) { File.Move(produced+".manifest",temporary+".manifest"); File.Move(temporary+".manifest",exact+".manifest"); }
                }
            }
            bool exactExists=false;
            foreach(string produced in Directory.GetFiles(directory)) if(Path.GetFileName(produced)==originalFilename) exactExists=true;
            if(!exactExists || new FileInfo(exact).Length==0) throw new IOException("Expected exact-filename bundle was not produced.");
            receipt.bundleSha256=Hash(exact); receipt.buildSucceeded=true;
            if(target==BuildTarget.StandaloneWindows || target==BuildTarget.StandaloneWindows64)
            {
                AssetBundle loaded=AssetBundle.LoadFromFile(exact);
                if(loaded==null) throw new IOException("New Windows bundle could not be reopened.");
                try
                {
                    receipt.containedScenes=loaded.GetAllScenePaths();
                    if(!loaded.isStreamedSceneAssetBundle || receipt.containedScenes.Length!=1 ||
                        !String.Equals(Path.GetFileName(receipt.containedScenes[0]),Path.GetFileName(scene),StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Reopened bundle does not contain the expected single native scene.");
                    receipt.editorBundleHeaderReloaded=true;
                }
                finally { loaded.Unload(false); }
            }
            File.WriteAllText(Path.Combine(directory,"build-receipt.json"),JsonUtility.ToJson(receipt,true));
        }
    }
}
