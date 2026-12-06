using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    [InitializeOnLoad] public static class SubstanceSnapshotBatch
    {
        [Serializable] public class Request { public string plan,snapshotRun; }
        [Serializable] public class TextureSource { public string name,sourceFile; public int colorSpace; public long pathId; }
        [Serializable] public class Root { public string path,sourceFile,name; public long pathId; public TextureSource[] textures; }
        [Serializable] public class Job { public string id,scene,bundle,containerProof; public Root[] roots; }
        [Serializable] public class Plan { public string id; public Job[] jobs; }
        [Serializable] public class Snapshot { public string sourceFile; public long materialPathId,texturePathId; public SubstanceTextureSnapshot.Evidence texture; }
        [Serializable] public class Result { public string id,scene,error,containerProof; public Snapshot[] snapshots; public bool passed; }
        [Serializable] public class Progress { public string id,state; public int completed,total,passed,failed; }
        static double next;
        static string cachedPlanPath;
        static Plan cachedPlan;
        static int currentIndex,passedCount,failedCount;
        static SubstanceSnapshotBatch() { EditorApplication.update+=Tick; }

        [MenuItem("Level Maker/Conversions/Recover missing textures")]
        static void StartMissingTextures()
        {
            Paths.AssertProject();
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new IOException("Finish Play Mode and imports before recovering textures.");
            string planPath=Path.Combine(Paths.Work,"SubstanceRecovery/Plans/missing-textures.json");
            Plan plan=JsonUtility.FromJson<Plan>(File.ReadAllText(planPath));
            if(plan==null || plan.jobs==null)throw new IOException("Missing texture recovery plan.");
            string root=Path.Combine(Paths.Work,"SubstanceRecovery/Batch");Directory.CreateDirectory(root);
            foreach(Job job in plan.jobs)
            {
                string existing=Path.Combine(root,"result-"+job.id+".json");
                if(File.Exists(existing))
                {
                    Result old=JsonUtility.FromJson<Result>(File.ReadAllText(existing));
                    if(old.passed)continue;
                    ArchiveManualRecoveryFile(existing);
                }
                ArchiveManualRecoveryFile(Path.Combine(root,"started-"+job.id+".json"));
            }
            string request=Path.Combine(root,"request.json");ArchiveManualRecoveryFile(request);
            File.WriteAllText(request,JsonUtility.ToJson(new Request {plan=planPath,snapshotRun=DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fffffff")},true));
            string progress=Path.Combine(root,"progress.json");ArchiveManualRecoveryFile(progress);
            File.WriteAllText(progress,JsonUtility.ToJson(new Progress {id=plan.id,state="capturing",completed=0,total=plan.jobs.Length,passed=0,failed=0},true));
            ArchiveManualRecoveryFile(Path.Combine(root,"STOP"));
            cachedPlan=null;cachedPlanPath=null;next=0;
            Debug.Log("[Level Maker] Recovering original textures for "+plan.jobs.Length+" levels. Use Conversions/Stop texture recovery to pause; after completion use Conversions/Add recovered levels to chooser.");
        }

        [MenuItem("Level Maker/Conversions/Stop texture recovery")]
        static void StopMissingTextures()
        {
            Paths.AssertProject();string marker=Path.Combine(Paths.Work,"SubstanceRecovery/Batch/STOP");
            if(!File.Exists(marker))File.WriteAllText(marker,"Paused by the user from the Level Maker menu.");
        }

        static void ArchiveManualRecoveryFile(string path)
        {
            if(!File.Exists(path))return;
            string folder=Path.Combine(Paths.Work,"Backups/ManualTextureRecovery/"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fffffff"));
            Directory.CreateDirectory(folder);File.Move(path,Path.Combine(folder,Path.GetFileName(path)));
        }
        static void Tick()
        {
            if(Path.GetFileName(Paths.Project)!="DragonLandLevelMaker" || EditorApplication.timeSinceStartup<next || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)return;
            next=EditorApplication.timeSinceStartup+2;
            string root=Path.Combine(Paths.Work,"SubstanceRecovery/Batch");string request=Path.Combine(root,"request.json");
            if(!File.Exists(request) || File.Exists(Path.Combine(root,"STOP")))return;
            Request command=JsonUtility.FromJson<Request>(File.ReadAllText(request));
            if(!Paths.Inside(command.plan,Path.Combine(Path.GetDirectoryName(Paths.Project),"DragonLandBatchConversion/Reports/AllGameDataLevels_20261012")) && !Paths.Inside(command.plan,Path.Combine(Paths.Work,"SubstanceRecovery/Plans")))throw new IOException("Snapshot plan outside owned conversion reports/plans");
            if(cachedPlan==null || cachedPlanPath!=command.plan)
            {
                cachedPlanPath=command.plan;cachedPlan=JsonUtility.FromJson<Plan>(File.ReadAllText(command.plan));currentIndex=0;passedCount=0;failedCount=0;
            }
            Plan plan=cachedPlan;
            while(currentIndex<plan.jobs.Length)
            {
                string existing=Path.Combine(root,"result-"+plan.jobs[currentIndex].id+".json");
                if(!File.Exists(existing))break;
                Result old=JsonUtility.FromJson<Result>(File.ReadAllText(existing));currentIndex++;if(old.passed)passedCount++;else failedCount++;
            }
            if(currentIndex>=plan.jobs.Length)
            {
                string finished=Path.Combine(root,"progress.json");ArchiveManualRecoveryFile(finished);
                File.WriteAllText(finished,JsonUtility.ToJson(new Progress {id=plan.id,state="complete",completed=currentIndex,total=plan.jobs.Length,passed=passedCount,failed=failedCount},true));
                File.WriteAllText(Path.Combine(root,"STOP"),"Texture recovery complete. Start another pass explicitly from the Level Maker menu.");
                Debug.Log("[Level Maker] Texture recovery complete: "+passedCount+" passed, "+failedCount+" failed. Use Conversions/Add recovered levels to chooser.");
                return;
            }
            int complete=currentIndex,passed=passedCount,failed=failedCount;Job selected=plan.jobs[currentIndex];
            if(selected!=null)
            {
                Job job=selected;string output=Path.Combine(root,"result-"+job.id+".json");string started=Path.Combine(root,"started-"+job.id+".json");
                if(File.Exists(started)) {Debug.LogError("[Level Maker] Interrupted graph snapshot retained; explicit recovery required: "+job.id);return;}
                Directory.CreateDirectory(root);Paths.WriteNew(started,JsonUtility.ToJson(job,true));
                Result result=new Result {id=job.id,scene=job.scene,containerProof=job.containerProof};AssetBundle bundle=null;
                List<Snapshot> snapshots=new List<Snapshot>();
                try
                {
                    if(!Paths.Inside(job.bundle,Path.Combine(Paths.Work,"SubstanceRecovery/DerivedBundles")))throw new IOException("Only byte-verified derived graph carriers may load");
                    if(!ProceduralMaterial.isSupported)throw new IOException("Substance engine unavailable");
                    bundle=AssetBundle.LoadFromFile(job.bundle);
                    if(bundle==null || bundle.isStreamedSceneAssetBundle)throw new IOException("Graph carrier is missing or still a scene bundle");
                    ProceduralMaterial[] loaded=bundle.LoadAllAssets<ProceduralMaterial>();
                    if(loaded.Length!=job.roots.Length)throw new IOException("Original procedural root count differs");
                    foreach(Root original in job.roots)
                    {
                        ProceduralMaterial material=bundle.LoadAsset<ProceduralMaterial>(original.path);
                        if(material==null)
                        {
                            int rootMatches=0;
                            foreach(ProceduralMaterial candidate in loaded)if(candidate.name==original.name){material=candidate;rootMatches++;}
                            if(rootMatches!=1)throw new IOException("Original procedural root name is absent or ambiguous: "+original.path+" / "+original.name);
                        }
                        if(material.name!=original.name)throw new IOException("Original PathID root name differs: "+original.path);
                        material.isReadable=true;material.RebuildTexturesImmediately();
                        Texture[] generated=material.GetGeneratedTextures();
                        foreach(TextureSource source in original.textures)
                        {
                            Texture texture=null;int matches=0;
                            foreach(Texture candidate in generated)if(candidate.name==source.name){texture=candidate;matches++;}
                            if(matches!=1)throw new IOException("Ambiguous or absent original procedural texture: "+source.name);
                            // The full source hash stays in the receipt. Short parents
                            // keep original texture names within Unity 5's path limit.
                            string path="Assets/LevelMaker/ConvertedAssets/SubstanceSnapshots_20261012/"+job.id.Substring(0,12)+"/"+(String.IsNullOrEmpty(command.snapshotRun) ? "" : "run-"+command.snapshotRun+"/")+"material-"+original.pathId+"/"+source.name+".texture2D";
                            SubstanceTextureSnapshot.Evidence evidence=SubstanceTextureSnapshot.Capture(texture,source.colorSpace,path);
                            if(evidence.nonzeroPixels==0)throw new IOException("Generated graph output is empty; retained without registration");
                            snapshots.Add(new Snapshot {sourceFile=source.sourceFile,materialPathId=original.pathId,texturePathId=source.pathId,texture=evidence});
                        }
                    }
                    result.snapshots=snapshots.ToArray();result.passed=true;
                }
                catch(Exception error){result.error=error.ToString();result.snapshots=snapshots.ToArray();Debug.LogException(error);}
                finally{if(bundle!=null)bundle.Unload(true);}
                Paths.WriteNew(output,JsonUtility.ToJson(result,true));complete++;if(result.passed)passed++;else failed++;
                currentIndex=complete;passedCount=passed;failedCount=failed;
            }
            string progress=Path.Combine(root,"progress.json");
            if(File.Exists(progress))
            {
                string archive=Path.Combine(root,"ProgressHistory/"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fffffff")+".json");Directory.CreateDirectory(Path.GetDirectoryName(archive));File.Move(progress,archive);
            }
            File.WriteAllText(progress,JsonUtility.ToJson(new Progress {id=plan.id,state=complete==plan.jobs.Length ? "complete" : "capturing",completed=complete,total=plan.jobs.Length,passed=passed,failed=failed},true));
            next=EditorApplication.timeSinceStartup+1;
        }
    }
}
