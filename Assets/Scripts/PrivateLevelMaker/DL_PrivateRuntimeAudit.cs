#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine;

// Bounded evidence for this private Play session; never fabricates a service response.
public static class DL_PrivateRuntimeAudit
{
    [Serializable] public class Evidence
    {
        public int fullDatabaseReads, fullConstructors, profileReads, rejectedNetworkAttempts;
        public double elapsedMs, parseMs;
        public string[] sources;
    }
    static int fullReads, constructors, profiles, rejected;
    static double parsing;
    static long origin;
    static readonly List<string> sources = new List<string>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        fullReads=constructors=profiles=rejected=0; parsing=0; sources.Clear(); origin=Stopwatch.GetTimestamp();
    }
    public static long Tick() { return Stopwatch.GetTimestamp(); }
    public static void DataRead(string resource, string text, long started)
    {
        if (!DL_LevelMakerNativeSession.Active) return;
        if (resource=="gamedata") fullReads++;
        if (resource=="LevelMakerGameplay") profiles++;
        parsing+=(Tick()-started)*1000.0/Stopwatch.Frequency;
        sources.Add("Resources/"+resource+" ("+Encoding.UTF8.GetByteCount(text)+" bytes)");
        UnityEngine.Debug.Log("[Level Maker data] "+sources[sources.Count-1]);
    }
    public static void FullConstructor()
    {
        if (DL_LevelMakerNativeSession.Active) constructors++;
    }
    public static void PackagedLocalization(string file)
    {
        if (DL_LevelMakerNativeSession.Active) sources.Add(file);
    }
    public static void LocalBundle(string file)
    {
        if (DL_LevelMakerNativeSession.Active)
            sources.Add("Local AssetBundle: " + file + " (" + new System.IO.FileInfo(file).Length + " bytes)");
    }
    public static void RejectNetwork(string caller)
    {
        if (DL_LevelMakerNativeSession.Active) rejected++;
        throw new InvalidOperationException("[Level Maker] Offline session cannot send a network request: "+caller);
    }
    public static Evidence Snapshot()
    {
        return new Evidence { fullDatabaseReads=fullReads,fullConstructors=constructors,profileReads=profiles,
            rejectedNetworkAttempts=rejected,parseMs=parsing,elapsedMs=(Tick()-origin)*1000.0/Stopwatch.Frequency,sources=sources.ToArray() };
    }
}
#endif
