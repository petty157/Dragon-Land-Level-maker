"""Apply small verified source updates without recompressing the large bundles.

Unchanged ZIP members retain their compressed bytes. The entire result is then
reopened and verified, and the previous archive is kept in the private workspace.
"""
import copy
import hashlib
import json
from pathlib import Path
import sys
import zipfile
from build_release import ROOT, PREFIX, payload, check_sensitive, verify_archive


def update(path):
    temporary = path.with_suffix(".updated.incomplete")
    backup = ROOT / "LevelMakerWork/ReleasePreparation/ArchiveBeforeEditorUpdateGuard.zip"
    if temporary.exists() or backup.exists():
        raise FileExistsError("Refusing to overwrite an update or its backup")
    replacements = {
        "Assets/ProCore/ProBuilder/About/Editor/pb_UpdateCheck.cs": payload("Assets/ProCore/ProBuilder/About/Editor/pb_UpdateCheck.cs"),
        "Assets/Resources/pc_bundle_manifest.txt": payload("Assets/Resources/pc_bundle_manifest.txt"),
        "RELEASE_CHECKS.json": (ROOT / "LevelMakerWork/ReleasePreparation/Checks/verification.json").read_bytes(),
    }
    for name, data in replacements.items():
        check_sensitive(name, data)
    with zipfile.ZipFile(path) as old, path.open("rb") as raw:
        manifest = json.loads(old.read(PREFIX + "MANIFEST.json"))
        rows = {r["path"]: r for r in manifest["files"]}
        for name, data in replacements.items():
            if name not in rows:
                raise ValueError("An update must replace an existing member")
            rows[name]["bytes"] = len(data)
            rows[name]["sha256"] = hashlib.sha256(data).hexdigest()
        replacements["MANIFEST.json"] = json.dumps(manifest, separators=(",", ":")).encode()
        entries = old.infolist()
        with zipfile.ZipFile(temporary, "x", compression=zipfile.ZIP_DEFLATED, compresslevel=1, allowZip64=True) as new:
            for i, info in enumerate(entries):
                name = info.filename.removeprefix(PREFIX)
                if name in replacements:
                    continue
                end = entries[i + 1].header_offset if i + 1 < len(entries) else old.start_dir
                remaining = end - info.header_offset
                cloned = copy.copy(info)
                cloned.header_offset = new.fp.tell()
                raw.seek(info.header_offset)
                while remaining:
                    block = raw.read(min(1024 * 1024, remaining))
                    if not block:
                        raise ValueError("Unexpected end of original ZIP")
                    new.fp.write(block)
                    remaining -= len(block)
                new.filelist.append(cloned)
                new.NameToInfo[cloned.filename] = cloned
                new.start_dir = new.fp.tell()
                new._didModify = True
                if i % 20000 == 0:
                    print("Copied archive members: " + str(i), flush=True)
            for name, data in replacements.items():
                new.writestr(PREFIX + name, data)
    verification = verify_archive(temporary)
    backup.parent.mkdir(parents=True, exist_ok=True)
    path.rename(backup)
    temporary.rename(path)
    with path.open("rb") as stream:
        digest = hashlib.file_digest(stream, "sha256").hexdigest()
    path.with_suffix(".zip.sha256").write_text(digest + "  " + path.name + "\n")
    verification["editorUpdateCheckDisabled"] = True
    path.with_suffix(".verification.json").write_text(json.dumps(verification, indent=2))
    print(json.dumps({"archive": str(path), "bytes": path.stat().st_size, "sha256": digest, **verification}), flush=True)


if __name__ == "__main__":
    update(Path(sys.argv[1]).resolve())
