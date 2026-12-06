using System;
using System.IO;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    // These actions run only when the user clicks the menu. No startup requests
    // are created and the existing recovery STOP marker remains untouched.
    internal static class RecoveredLevelsMenu
    {
        static Process worker;
        static string logPath;

        [MenuItem("Level Maker/Conversions/Add recovered levels to chooser")]
        static void AddRecoveredLevels()
        {
            Paths.AssertProject();
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new IOException("Finish Play Mode and imports before adding recovered levels.");
            if (worker != null) throw new IOException("Recovered level integration is already running.");
            string batch=Path.Combine(Paths.Work,"SubstanceRecovery/Batch");
            if (File.Exists(Path.Combine(batch,"request.json")) && !File.Exists(Path.Combine(batch,"STOP")))
            {
                string progressPath=Path.Combine(batch,"progress.json");
                SubstanceSnapshotBatch.Progress progress=File.Exists(progressPath) ? JsonUtility.FromJson<SubstanceSnapshotBatch.Progress>(File.ReadAllText(progressPath)) : null;
                if(progress==null || progress.completed<progress.total)
                    throw new IOException("Wait for texture recovery to finish, or use Stop texture recovery, before adding levels.");
            }
            string python=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs/Python/Python313/python.exe");
            string script=Path.Combine(Paths.Work,"Tools/add_recovered_levels.py");
            if (!File.Exists(python) || !File.Exists(script)) throw new IOException("Level Maker's file conversion runtime is unavailable.");
            logPath=Path.Combine(Paths.Work,"Reports/ManualRecovery/"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fffffff")+".log");
            Directory.CreateDirectory(Path.GetDirectoryName(logPath));
            ProcessStartInfo start=new ProcessStartInfo(python,"\""+script+"\"");
            start.WorkingDirectory=Paths.Project;start.UseShellExecute=false;start.CreateNoWindow=true;
            start.RedirectStandardOutput=true;start.RedirectStandardError=true;
            worker=new Process();worker.StartInfo=start;
            worker.OutputDataReceived+=CaptureLine;worker.ErrorDataReceived+=CaptureLine;
            worker.Start();worker.BeginOutputReadLine();worker.BeginErrorReadLine();
            EditorApplication.update+=WatchWorker;
            UnityEngine.Debug.Log("[Level Maker] Adding recovered scenes in the background. Log: "+logPath);
        }

        static readonly object logLock=new object();
        static void CaptureLine(object sender,DataReceivedEventArgs e)
        {
            // Background callbacks perform file I/O only, never Unity calls.
            if (e.Data==null)return;
            lock(logLock)File.AppendAllText(logPath,e.Data+Environment.NewLine);
        }

        static void WatchWorker()
        {
            if(worker==null || !worker.HasExited)return;
            worker.WaitForExit();int code=worker.ExitCode;worker.Close();worker=null;
            EditorApplication.update-=WatchWorker;
            if(code!=0){UnityEngine.Debug.LogError("[Level Maker] Recovery integration stopped; original files retained. See "+logPath);return;}
            AssetDatabase.Refresh();
            UnityEngine.Debug.Log("[Level Maker] Recovered levels added. Click Refresh in the level chooser.");
        }
    }
}
