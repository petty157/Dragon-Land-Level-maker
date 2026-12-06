using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragonLand.LevelMaker
{
    internal static class Export
    {
        internal static string Module(BuildTarget target)
        {
            switch (target)
            {
                case BuildTarget.StandaloneWindows: case BuildTarget.StandaloneWindows64: return "WindowsStandaloneSupport";
                case BuildTarget.Android: return "AndroidPlayer";
                case BuildTarget.iOS: return "iOSSupport";
                default: return null;
            }
        }
        internal static string Hash(string path)
        {
            using (SHA256 sha = SHA256.Create()) using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
        }
        internal static Report Build(BuildTarget target, string parent)
        {
            using (new EditorOperation("Exporting level", "Checking the scene and its dependencies...")) { return BuildCore(target, parent); }
        }
        private static Report BuildCore(BuildTarget target, string parent)
        {
            Paths.AssertProject(); Report report = Validation.Run(Purpose.BundleExport, target);
            ConvertedLevelCatalog.Entry converted = ConvertedLevelCatalog.Find(SceneManager.GetActiveScene().path);
            if (EditorApplication.isPlayingOrWillChangePlaymode) report.Add(true, "Stop Play Mode before building.", null);
            string allowed = Paths.Exports;
            if (!String.Equals(Path.GetFullPath(parent), Path.GetFullPath(allowed), StringComparison.OrdinalIgnoreCase) && !Paths.Inside(parent, allowed))
                report.Add(true, "Choose an output directory under " + allowed + ". This protects all original bundles.", null);
            Paths.NoLinks(parent);
            foreach (string file in Directory.GetFiles(Application.dataPath, "*", SearchOption.AllDirectories))
                if (Path.GetExtension(file).Equals(".assetBundle", StringComparison.OrdinalIgnoreCase) || Path.GetExtension(file).Equals(".unity3d", StringComparison.OrdinalIgnoreCase))
                    report.Add(true, "Remove prebuilt bundle input from this project: " + file, null);
            if (report.Errors > 0) return report;
            Scene scene = SceneManager.GetActiveScene(); string entry = Path.GetFileNameWithoutExtension(scene.path);
            string buildScene = Validation.Components(scene, "DL_LevelMakerLevel").Count > 0 || Validation.Components(scene, "DL_LevelMakerElement").Count > 0 ? AuthoringExportStaging.Prepare(scene) : scene.path;
            string output = Path.Combine(parent, target + "_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fffffff"));
            if (converted != null)
            {
                DragonLand.BatchConversion.PlatformBundleBuild.Build(buildScene, output, converted.originalFilename, target);
                report.Add(false, "Unity rebuilt " + converted.originalFilename + ". Native inputs and bundle header are recorded in build-receipt.json; device and gameplay parity require separate tests.", null);
                EditorUtility.RevealInFinder(output);
                return report;
            }
            string bundle = Path.Combine(output, entry + ".assetBundle");
            EditorOperation.BeforeDialog();
            if (!EditorUtility.DisplayDialog("Build streamed-scene AssetBundle", "Build the saved native scene:\n" + scene.path + "\n\nTarget: " + target + "\nOutput: " + bundle + "\n\nThis executes Unity's build pipeline. Runtime and visual compatibility will remain unverified.", "Build", "Cancel")) return report;
            EditorOperation.Report("Building the level bundle...", .5f);
            if (Directory.Exists(output)) throw new IOException("Fresh output directory already exists.");
            Paths.NoLinks(output); Directory.CreateDirectory(output);
            StringBuilder receipt = new StringBuilder();
            receipt.Append("Unity=").Append(Application.unityVersion).Append("\nTarget=").Append(target).Append("\nScene=").Append(scene.path).Append("\nEntry=").Append(entry).Append('\n');
            foreach (string input in AssetDatabase.GetDependencies(new string[] { scene.path }))
                if (File.Exists(Paths.Full(input))) receipt.Append("Input ").Append(Hash(Paths.Full(input))).Append(' ').Append(input).Append('\n');
            Paths.WriteNew(Path.Combine(output, "inputs.txt"), receipt.ToString());
            uint crc;
#pragma warning disable 618
            string error = BuildPipeline.BuildStreamedSceneAssetBundle(new string[] { buildScene }, bundle, target, out crc, BuildOptions.None);
#pragma warning restore 618
            if (!String.IsNullOrEmpty(error))
            {
                Paths.WriteNew(Path.Combine(output, "FAILED.txt"), error); report.Add(true, "Unity build failed: " + error + ". Partial outputs retained in " + output, null); return report;
            }
            if (!File.Exists(bundle) || new FileInfo(bundle).Length == 0) throw new IOException("Unity returned no usable bundle file.");
            EditorOperation.Report("Checking the exported bundle...", .95f);
            Paths.WriteNew(Path.Combine(output, "receipt.txt"), receipt + "CRC=" + crc + "\nBundleSHA256=" + Hash(bundle) + "\nBuild returned success. Gameplay and visual compatibility remain UNVERIFIED.\n");
            report.Add(false, "Unity build returned success: " + bundle + ". Perform the user-run A/B comparison before claiming compatibility.", null);
            EditorUtility.RevealInFinder(bundle); return report;
        }
    }
}
