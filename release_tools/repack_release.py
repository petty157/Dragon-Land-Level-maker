"""Revise a release and retain its already-compressed, unchanged members."""
import argparse
import copy
import hashlib
import json
from pathlib import Path
import zipfile
from build_release import ROOT, PREFIX, payload, check_sensitive, missing_asset_directories, verify_archive


def repack(source, destination, replace):
    temporary = destination.with_suffix(".incomplete")
    if destination.exists() or temporary.exists():
        raise FileExistsError("Choose a new release output name")
    changes = {}
    for name in replace:
        if name == "README.txt":
            data = (ROOT / "RELEASE_README.txt").read_bytes()
        elif name == "RELEASE_CHECKS.json":
            data = (ROOT / "LevelMakerWork/ReleasePreparation/Checks/verification.json").read_bytes()
        else:
            data = payload(name)
        check_sensitive(name, data)
        changes[name] = data
    with zipfile.ZipFile(source) as old, source.open("rb") as raw:
        manifest = json.loads(old.read(PREFIX + "MANIFEST.json"))
        rows = {r["path"]: r for r in manifest["files"]}
        directories = missing_asset_directories(rows, lambda name: old.read(PREFIX + name))
        for directory in directories:
            changes[directory] = b""
        for name, data in changes.items():
            rows[name] = {"path": name, "bytes": len(data), "sha256": hashlib.sha256(data).hexdigest()}
        manifest["files"] = list(rows.values())
        changes["MANIFEST.json"] = json.dumps(manifest, separators=(",", ":")).encode()
        entries = old.infolist()
        with zipfile.ZipFile(temporary, "x", compression=zipfile.ZIP_DEFLATED, compresslevel=1, allowZip64=True) as new:
            for i, info in enumerate(entries):
                if info.filename.removeprefix(PREFIX) in changes:
                    continue
                end = entries[i + 1].header_offset if i + 1 < len(entries) else old.start_dir
                remaining = end - info.header_offset
                copied = copy.copy(info)
                copied.header_offset = new.fp.tell()
                raw.seek(info.header_offset)
                while remaining:
                    block = raw.read(min(1024 * 1024, remaining))
                    if not block:
                        raise ValueError("Truncated source archive")
                    new.fp.write(block)
                    remaining -= len(block)
                new.filelist.append(copied)
                new.NameToInfo[copied.filename] = copied
                new.start_dir = new.fp.tell()
                new._didModify = True
                if i % 20000 == 0:
                    print("Copied members:", i, flush=True)
            for name, data in changes.items():
                new.writestr(PREFIX + name, data)
    verification = verify_archive(temporary)
    temporary.rename(destination)
    with destination.open("rb") as stream:
        digest = hashlib.file_digest(stream, "sha256").hexdigest()
    destination.with_suffix(".zip.sha256").write_text(digest + "  " + destination.name + "\n")
    destination.with_suffix(".verification.json").write_text(json.dumps(verification, indent=2))
    print(json.dumps({"archive": str(destination), "addedEmptyDirectories": len(directories), "sha256": digest, **verification}), flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("destination", type=Path)
    parser.add_argument("--replace", action="append", default=[])
    args = parser.parse_args()
    repack(args.source.resolve(), args.destination.resolve(), args.replace)
