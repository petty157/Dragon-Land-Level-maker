"""Build and independently verify the offline authoring distribution; never launches Unity.

Only the resulting ZIP is a distribution. The development folder is private.
Run test_release.py and verify_without_unity.py before building.
"""
import argparse
from concurrent.futures import ThreadPoolExecutor
import hashlib
import json
import os
from pathlib import Path, PurePosixPath
import re
import stat
import zipfile

ROOT = Path(__file__).resolve().parents[1]
PREFIX = "DragonLandLevelMaker/"
PRIVATE_ROOTS = (
    "Assets/LevelMaker/ExportStaging", "Assets/LevelMaker/PlayStaging",
    "Assets/LevelMaker/SessionRecovery", "Assets/LevelMaker/UserLevels",
    "Assets/LevelMaker/UserAssets",
)
PRIVATE_FILES = {"Assets/Editor/DragonLandLevelMaker/ReconstructionWorkspace.txt"}
CATALOGS = {"LevelMakerWork/ConvertedLevels/" + name for name in ("registry.json", "library.json", "available.json")}
TEXT_SUFFIXES = {".cs", ".txt", ".json", ".asset", ".meta", ".prefab", ".unity", ".mat", ".shader", ".controller", ".xml", ".anim"}
GUID = re.compile(rb"\bguid:\s*([a-fA-F0-9]{32})")
SECRET = re.compile(rb"-----BEGIN (?:RSA |EC |OPENSSH |DSA |ENCRYPTED )?PRIVATE KEY-----|"
                    rb"gh[pousr]_[A-Za-z0-9]{30,}\b|github_pat_[A-Za-z0-9_]{40,}\b|"
                    rb"xox[baprs]-[A-Za-z0-9-]{15,}\b|AKIA[A-Z0-9]{16}\b")
SECRET_FIELDS = re.compile(r"(?i)^(?:password|passwd|private_key|client_secret|bot_secret|discord_bot_token|security_token|push_token|access_token|refresh_token)$")


def allowed(name):
    p = PurePosixPath(name)
    if p.is_absolute() or ".." in p.parts or "\\" in name or ":" in name:
        return False
    base = name[:-5] if name.endswith(".meta") else name
    b = PurePosixPath(base)
    if any(base == r or base.startswith(r + "/") for r in PRIVATE_ROOTS) or base in PRIVATE_FILES:
        return False
    if any(part.startswith(".") for part in b.parts):
        return False
    if any(s in b.name.lower() for s in (".bak", ".backup", ".orig")):
        return False
    if b.suffix.lower() in {".db", ".db-wal", ".db-shm", ".sqlite", ".sqlite-wal", ".sqlite-shm", ".sqlite3", ".sqlite3-wal", ".sqlite3-shm", ".sql", ".log", ".zip", ".7z", ".apk", ".exe", ".pdb", ".mdb", ".pyc", ".key", ".pfx", ".p12", ".keystore", ".jks"}:
        return False
    if b.suffix.lower() == ".pem" and base != "Assets/StreamingAssets/cacert.pem":
        return False
    return (name.startswith("Assets/") or
            name.startswith("ProjectSettings/") and p.suffix in {".asset", ".txt"} or
            name in CATALOGS or
            name == "LevelMakerWork/Reports/object-library-protected.txt" or
            name.startswith("LevelMakerWork/Reports/ProtectedSupplements/") and p.suffix == ".txt" or
            name.startswith("Converted_PC_Bundles/") and p.suffix.lower() == ".assetbundle" or
            name in {"README.txt", "RELEASE_CHECKS.json", "MANIFEST.json"})


def check_sensitive(name, data):
    if not allowed(name):
        raise ValueError("File is outside the distribution allowlist: " + name)
    if data.startswith(b"SQLite format 3\x00") or SECRET.search(data):
        raise ValueError("Private database or credential material found in: " + name)
    if PurePosixPath(name).suffix == ".json" or (PurePosixPath(name).suffix == ".txt" and data.lstrip().startswith((b"{", b"["))):
        def walk(value):
            if isinstance(value, dict):
                for key, child in value.items():
                    if SECRET_FIELDS.fullmatch(key) and child not in (None, "", False, 0, [], {}):
                        raise ValueError("Nonempty credential field in: " + name + " (" + key + ")")
                    walk(child)
            elif isinstance(value, list):
                for child in value:
                    walk(child)
        walk(json.loads(data))


def portable_json(value):
    if isinstance(value, dict):
        return {key: portable_json(child) for key, child in value.items()}
    if isinstance(value, list):
        return [portable_json(child) for child in value]
    if isinstance(value, str) and re.match(r"^[A-Za-z]:[\\/]", value):
        normal = value.replace("\\", "/")
        own = ROOT.as_posix()
        if normal.lower().startswith(own.lower() + "/"):
            return normal[len(own) + 1:]
        # External provenance stays identifiable by basename, without a developer's paths.
        return normal.rsplit("/", 1)[-1]
    return value


def payload(name):
    data = (ROOT / name).read_bytes()
    suffix = PurePosixPath(name).suffix
    if name in CATALOGS or name.endswith(".conversion.json"):
        data = (json.dumps(portable_json(json.loads(data)), indent=2, ensure_ascii=False) + "\n").encode("utf-8")
    elif suffix in {".cs", ".txt", ".json"}:
        text = data.decode("utf-8-sig")
        # Disabled inherited diagnostic paths must not disclose a developer's machine layout.
        for variant in (str(ROOT), str(ROOT).replace("\\", "\\\\"), ROOT.as_posix()):
            text = text.replace(variant, ".")
        for variant in (r"C:\Users\krist", r"C:\\Users\\krist", "C:/Users/krist",
                        r"C:\Projects\Social Slop", r"C:\\Projects\\Social Slop", "C:/Projects/Social Slop"):
            text = text.replace(variant, "__development_path__")
        data = text.encode("utf-8")
    if name.startswith("LevelMakerWork/Reports/"):
        data = b"Protected source assets. Create an owned copy in UserAssets before editing.\n"
    if name == "ProjectSettings/UnityConnectSettings.asset":
        data = re.sub(rb"(m_Enabled: )1", rb"\g<1>0", data)
    return data


def source_files():
    selected, all_meta = set(), []
    for folder in ("Assets", "ProjectSettings"):
        for current, dirs, files in os.walk(ROOT / folder, followlinks=False):
            current = Path(current)
            if current.is_symlink() or current.is_junction():
                raise ValueError("Linked directories are not allowed: " + str(current))
            for file in files:
                p = current / file
                if p.is_symlink() or p.is_junction():
                    raise ValueError("Linked files are not allowed: " + str(p))
                name = p.relative_to(ROOT).as_posix()
                if name.startswith("Assets/") and name.endswith(".meta"):
                    all_meta.append(name)
                if allowed(name):
                    selected.add(name)
    selected.update(CATALOGS)
    selected.add("LevelMakerWork/Reports/object-library-protected.txt")
    selected.update(p.relative_to(ROOT).as_posix() for p in (ROOT / "LevelMakerWork/Reports/ProtectedSupplements").glob("*.txt"))
    for line in (ROOT / "Assets/Resources/pc_bundle_manifest.txt").read_text().splitlines():
        if not line.strip() or line.startswith("#"):
            continue
        fields = line.split("|")
        physical = fields[2] if len(fields) > 2 else fields[0]
        name = "Converted_PC_Bundles/" + physical.replace("\\", "/")
        if not allowed(name) or not (ROOT / name).is_file():
            raise ValueError("Missing or invalid local bundle: " + name)
        selected.add(name)
    return sorted(selected), all_meta


def guid_index(names):
    def read(name):
        match = GUID.search((ROOT / name).read_bytes())
        return (match[1].lower().decode(), name[:-5]) if match else None
    result = {}
    with ThreadPoolExecutor(max_workers=12) as pool:
        for item in pool.map(read, names):
            if item:
                result.setdefault(item[0], set()).add(item[1])
    return result


def validate_bundle_routes(rows, routing):
    by_name = {row["path"]: row for row in rows}
    count = 0
    for line in routing.decode("utf-8-sig").splitlines():
        if not line or line.startswith("#"):
            continue
        fields = line.split("|")
        physical = fields[2] if len(fields) > 2 else fields[0]
        name = "Converted_PC_Bundles/" + physical.replace("\\", "/")
        row = by_name.get(name)
        if row is None or row["sha256"] != fields[1]:
            raise ValueError("Stale or missing local bundle route: " + name)
        count += 1
    return count


def missing_asset_directories(names, read):
    """Unity folder metadata needs its directory even when it contains no files."""
    names = set(names)
    implied = {parent.as_posix() for name in names for parent in PurePosixPath(name).parents}
    implied.update(name.rstrip("/") for name in names if name.endswith("/"))
    return sorted(name[:-5] + "/" for name in names
                  if name.startswith("Assets/") and name.endswith(".meta") and
                  name[:-5] not in names and name[:-5] not in implied and
                  re.search(rb"(?m)^folderAsset:\s*yes", read(name)))


def verify_archive(path):
    with zipfile.ZipFile(path) as archive:
        names = archive.namelist()
        if len(set(names)) != len(names):
            raise ValueError("Duplicate archive entries")
        manifest = json.loads(archive.read(PREFIX + "MANIFEST.json"))
        expected = {PREFIX + row["path"] for row in manifest["files"]} | {PREFIX + "MANIFEST.json"}
        if set(names) != expected:
            raise ValueError("Archive content differs from its manifest")
        for i, row in enumerate(manifest["files"]):
            data = archive.read(PREFIX + row["path"])
            check_sensitive(row["path"], data)
            if len(data) != row["bytes"] or hashlib.sha256(data).hexdigest() != row["sha256"]:
                raise ValueError("Archive hash mismatch: " + row["path"])
            if i % 10000 == 0:
                print("Verified archive files: " + str(i), flush=True)
        check_sensitive("MANIFEST.json", archive.read(PREFIX + "MANIFEST.json"))
        missing_dirs = missing_asset_directories([row["path"] for row in manifest["files"]], lambda name: archive.read(PREFIX + name))
        if missing_dirs:
            raise ValueError("Unity folder metadata has no directory entry: " + missing_dirs[0])
        routing = "Assets/Resources/pc_bundle_manifest.txt"
        route_count = validate_bundle_routes(manifest["files"], archive.read(PREFIX + routing)) if any(row["path"] == routing for row in manifest["files"]) else 0
        return {"verifiedFiles": len(names), "bundleRoutesVerified": route_count, "privateDatabaseFiles": 0, "credentialFindings": 0,
                "manifestHashesVerified": True, "assetDirectoriesVerified": True, "archiveCheckUsesUnity": False}


def build(path):
    if path.exists():
        raise FileExistsError("Refusing to overwrite an existing release")
    checks = json.loads((ROOT / "LevelMakerWork/ReleasePreparation/Checks/verification.json").read_text())
    if not all(checks.get(key) for key in ("runtimeCompilation", "editorCompilation", "networkPolicyTests")):
        raise ValueError("Run verify_without_unity.py successfully first")
    files, meta = source_files()
    selected = set(files)
    print("Selected distribution files: " + str(len(files)), flush=True)
    guids = guid_index(meta)
    print("Indexed asset GUIDs: " + str(len(guids)), flush=True)
    # Check references before creating a potentially large archive. Report only
    # dependencies newly omitted by this distribution, not inherited missing GUIDs.
    omitted = {guid: candidates for guid, candidates in guids.items() if not candidates.intersection(selected)}
    missing = set()
    for i, name in enumerate(files):
        if name.startswith("Assets/") and PurePosixPath(name).suffix in TEXT_SUFFIXES and not name.endswith(".meta"):
            data = payload(name)
            check_sensitive(name, data)
            for guid in GUID.findall(data):
                missing.update((name, p) for p in omitted.get(guid.lower().decode(), ()))
        if i % 10000 == 0:
            print("Preflight files: " + str(i), flush=True)
    if missing:
        (ROOT / "LevelMakerWork/ReleasePreparation/excluded-dependencies.json").write_text(json.dumps(sorted(missing), indent=2))
        raise ValueError("Distribution would omit referenced assets; see excluded-dependencies.json")
    rows, missing = [], set()
    path.parent.mkdir(parents=True, exist_ok=True)
    temporary = path.with_suffix(".incomplete")
    if temporary.exists():
        raise FileExistsError("A prior incomplete build requires inspection: " + str(temporary))
    with zipfile.ZipFile(temporary, "x", compression=zipfile.ZIP_DEFLATED, compresslevel=1, allowZip64=True) as archive:
        def add(name, data):
            check_sensitive(name, data)
            archive.writestr(PREFIX + name, data)
            rows.append({"path": name, "bytes": len(data), "sha256": hashlib.sha256(data).hexdigest()})
        for i, name in enumerate(files):
            data = payload(name)
            if name.startswith("Assets/") and PurePosixPath(name).suffix in TEXT_SUFFIXES and not name.endswith(".meta"):
                for guid in GUID.findall(data):
                    candidates = guids.get(guid.lower().decode(), set())
                    if candidates and not candidates.intersection(selected):
                        missing.update((name, candidate) for candidate in candidates)
            add(name, data)
            if i % 5000 == 0:
                print("Packaged files: " + str(i), flush=True)
        if missing:
            (ROOT / "LevelMakerWork/ReleasePreparation/excluded-dependencies.json").write_text(json.dumps(sorted(missing), indent=2))
            raise ValueError("Distribution would omit referenced assets; see excluded-dependencies.json")
        add("README.txt", (ROOT / "RELEASE_README.txt").read_bytes())
        add("RELEASE_CHECKS.json", (json.dumps(checks, indent=2) + "\n").encode())
        for directory in missing_asset_directories(files, lambda name: (ROOT / name).read_bytes()):
            add(directory, b"")
        validate_bundle_routes(rows, payload("Assets/Resources/pc_bundle_manifest.txt"))
        manifest = {"formatVersion": 1, "unityVersion": "5.6.7f1", "channel": "release-candidate", "files": rows}
        archive.writestr(PREFIX + "MANIFEST.json", json.dumps(manifest, separators=(",", ":")))
    verification = verify_archive(temporary)
    temporary.rename(path)
    with path.open("rb") as stream:
        digest = hashlib.file_digest(stream, "sha256").hexdigest()
    path.with_suffix(".zip.sha256").write_text(digest + "  " + path.name + "\n")
    path.with_suffix(".verification.json").write_text(json.dumps(verification, indent=2))
    print(json.dumps({"archive": str(path), "bytes": path.stat().st_size, "sha256": digest, **verification}), flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("--verify-only", action="store_true")
    args = parser.parse_args()
    if args.verify_only:
        print(json.dumps(verify_archive(args.output), indent=2))
    else:
        build(args.output.resolve())
