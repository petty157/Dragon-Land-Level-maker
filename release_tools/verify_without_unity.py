"""Compile project sources and exercise the real network policy. Never runs Unity."""
import json
import os
from pathlib import Path
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[1]
DATA = Path(r"C:\Program Files\Unity\Hub\Editor\5.6.7f1\Editor\Data")
CSC = Path(os.environ.get("WINDIR", r"C:\Windows")) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"
OUT = ROOT / "LevelMakerWork/ReleasePreparation/Checks"


def run_compiler(name, sources, references, extra=()):
    response = OUT / (name + ".rsp")
    output = OUT / (name + (".exe" if "-target:exe" in extra else ".dll"))
    args = ["-target:library", "-r:System.Core.dll", "-r:System.Xml.dll", "-r:System.Runtime.Serialization.dll",
            "-define:UNITY_EDITOR,UNITY_EDITOR_WIN,UNITY_STANDALONE,UNITY_STANDALONE_WIN,DL_PC_RESTORE,UNITY_5_6,UNITY_5_6_OR_NEWER,UNITY_5_3_OR_NEWER",
            '-out:"' + str(output) + '"']
    args.extend(extra)
    args.extend('-r:"' + str(p) + '"' for p in references)
    args.extend('"' + str(p) + '"' for p in sources)
    response.write_text("\n".join(args), encoding="utf-8")
    result = subprocess.run([str(CSC), "-nologo", "@" + str(response)], capture_output=True, text=True)
    (OUT / (name + ".log")).write_text(result.stdout + result.stderr, encoding="utf-8")
    errors = [line for line in (result.stdout + result.stderr).splitlines() if "error " in line]
    print(json.dumps({"check": name, "exitCode": result.returncode, "sources": len(sources), "errors": errors[:15]}), flush=True)
    if result.returncode:
        raise RuntimeError("Compilation failed: " + str(OUT / (name + ".log")))
    return output


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    references = [DATA / "Managed/UnityEngine.dll", DATA / "Managed/UnityEditor.dll"]
    references += list((DATA / "UnityExtensions/Unity/GUISystem").glob("*.dll"))
    references += list((DATA / "UnityExtensions/Unity/Networking").glob("*.dll"))
    references += list((ROOT / "Assets/Plugins/Managed").glob("*.dll"))
    references += list((ROOT / "Assets/ProCore").rglob("*.dll"))
    references += [ROOT / "Library/ScriptAssemblies/Assembly-CSharp-firstpass.dll"]
    sources = [p for folder in ("Scripts", "Editor", "ProCore", "PrivateLevelMaker")
               for p in (ROOT / "Assets" / folder).rglob("*.cs")]
    runtime = [p for p in sources if "Editor" not in p.parts]
    editor = [p for p in sources if "Editor" in p.parts]
    runtime_dll = run_compiler("Assembly-CSharp", runtime, references)
    run_compiler("Assembly-CSharp-Editor", editor, references + [runtime_dll])
    policy_test = OUT / "NetworkPolicyProbe.cs"
    policy_test.write_text('''using System;
class NetworkPolicyProbe {
    static int checks;
    static void Check(string input, bool allowed) {
        bool result = true;
        try { DL_LevelMakerReleaseSafety.RequireLocalFile(input, "probe"); }
        catch (InvalidOperationException) { result = false; }
        if (result != allowed) throw new Exception("Unexpected network policy result for case " + checks);
        checks++;
    }
    static void Main() {
        Check("file:///C:/LevelMaker/dragon.assetBundle", true);
        Check("file:///C:/Level%20Maker/fr.json", true);
        Check("https://example.invalid/path?token=private", false);
        Check("http://127.0.0.1:5192/", false);
        Check("http://localhost/", false);
        Check("file://remote-server/share/file", false);
        Check(@"\\\\remote-server\\share\\file", false);
        Check("ftp://example.invalid/file", false);
        Check("relative/file", false);
        Check("", false); Check(null, false);
        try { DL_LevelMakerReleaseSafety.RejectNetwork("probe"); throw new Exception("Network accepted"); }
        catch (InvalidOperationException error) { if (error.Message.Contains("token=")) throw new Exception("URL leaked"); }
        Console.WriteLine("Network policy cases passed: " + (checks + 1));
    }
}''', encoding="utf-8")
    probe = run_compiler("NetworkPolicyProbe", [ROOT / "Assets/Scripts/PrivateLevelMaker/DL_LevelMakerReleaseSafety.cs", policy_test], [], ["-target:exe"])
    result = subprocess.run([str(probe)], capture_output=True, text=True)
    print(result.stdout.strip(), flush=True)
    if result.returncode:
        raise RuntimeError(result.stderr)
    (OUT / "verification.json").write_text(json.dumps({"runtimeCompilation": True, "editorCompilation": True,
        "networkPolicyTests": True, "unityLaunched": False, "runtimeTested": False}, indent=2))


if __name__ == "__main__":
    main()
