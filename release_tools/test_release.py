"""Regression tests for the distribution's private-data boundary."""
import json
import hashlib
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch
import zipfile
from build_release import allowed, check_sensitive, portable_json, validate_bundle_routes, missing_asset_directories
import update_verified_archive


class ReleaseBoundaryTests(unittest.TestCase):
    def test_private_paths_never_ship(self):
        for path in ("dev_server/data/game_server.db", "dev_server/.env", "Library/Profile.json",
                     "LevelMakerWork/Backups/private.json", "Assets/LevelMaker/SessionRecovery/snapshot.unity",
                     "Assets/LevelMaker/UserLevels/mine.unity", "Assets/LevelMaker/UserLevels.meta",
                     "Assets/LevelMaker/UserAssets/mine.asset", "Assets/hidden.db", "Assets/hidden.db.meta",
                     "Assets/hidden.db-wal", "Assets/hidden.sqlite-shm", "Assets/private.sql",
                     "Assets/private.pem", "Assets/x.key", "Assets/.env", "Assets/test.asset.bak",
                     "../private.txt", "Assets/../../private.txt", "Assets/C:/private.txt",
                     "ProjectSettings/QualitySettings.asset.bak_phase2"):
            with self.subTest(path=path):
                self.assertFalse(allowed(path))

    def test_required_project_data_is_allowed(self):
        for path in ("Assets/Scripts/PrivateLevelMaker/DL_LevelMakerReleaseSafety.cs",
                     "Assets/StreamingAssets/localization/fr.json", "Assets/StreamingAssets/cacert.pem",
                     "ProjectSettings/ProjectVersion.txt", "LevelMakerWork/ConvertedLevels/library.json",
                     "Converted_PC_Bundles/dragons/DragonFire.assetBundle"):
            self.assertTrue(allowed(path), path)

    def test_database_disguised_as_asset_is_rejected(self):
        with self.assertRaises(ValueError):
            check_sensitive("Assets/ordinary.asset", b"SQLite format 3\x00private")

    def test_private_key_disguised_as_certificate_is_rejected(self):
        with self.assertRaises(ValueError):
            check_sensitive("Assets/StreamingAssets/cacert.pem", b"-----BEGIN PRIVATE KEY-----\nfixture")

    def test_credential_patterns_are_rejected_inside_binary_assets(self):
        fixtures = [b"ghp_" + b"A" * 36, b"github_pat_" + b"A" * 45,
                    b"xoxb-" + b"a" * 20, b"AKIA" + b"A" * 16]
        for token in fixtures:
            with self.subTest(prefix=token[:4]), self.assertRaises(ValueError):
                check_sensitive("Assets/ordinary.asset", b"binary-prefix" + token + b"\x00")

    def test_credentials_in_json_are_rejected(self):
        for key in ("security_token", "client_secret", "discord_bot_token", "password", "push_token"):
            with self.subTest(key=key), self.assertRaises(ValueError):
                check_sensitive("Assets/config.json", json.dumps({"nested": [{key: "synthetic-fixture"}]}).encode())
        check_sensitive("Assets/config.json", b'{"client_secret":""}')

    def test_external_provenance_is_portable(self):
        self.assertEqual(portable_json({"path": r"C:\Users\Developer\private\level.assetBundle"}),
                         {"path": "level.assetBundle"})

    def test_archive_update_preserves_unchanged_compressed_members(self):
        with tempfile.TemporaryDirectory(prefix="levelmaker-release-test-") as temporary:
            root = Path(temporary).resolve()
            self.assertTrue(root.is_relative_to(Path(tempfile.gettempdir()).resolve()))
            checks = root / "LevelMakerWork/ReleasePreparation/Checks/verification.json"
            checks.parent.mkdir(parents=True)
            checks.write_text('{"runtimeCompilation":true}')
            guard = "Assets/ProCore/ProBuilder/About/Editor/pb_UpdateCheck.cs"
            original = {"README.txt": b"A" * 50000, guard: b"old editor source", "RELEASE_CHECKS.json": b"{}",
                        "Assets/Resources/pc_bundle_manifest.txt": b"# fixture\n"}
            manifest = {"files": [{"path": name, "bytes": len(data), "sha256": hashlib.sha256(data).hexdigest()}
                                  for name, data in original.items()]}
            archive = root / "test.zip"
            with zipfile.ZipFile(archive, "x", compression=zipfile.ZIP_DEFLATED) as output:
                for name, data in original.items():
                    output.writestr("DragonLandLevelMaker/" + name, data)
                output.writestr("DragonLandLevelMaker/MANIFEST.json", json.dumps(manifest))
            with zipfile.ZipFile(archive) as before:
                compressed_size = before.getinfo("DragonLandLevelMaker/README.txt").compress_size
            with patch.object(update_verified_archive, "ROOT", root), patch.object(update_verified_archive, "payload", side_effect=lambda name: b"guarded editor source" if name == guard else b"# fixture\n"):
                update_verified_archive.update(archive)
            with zipfile.ZipFile(archive) as after:
                self.assertEqual(after.read("DragonLandLevelMaker/README.txt"), original["README.txt"])
                self.assertEqual(after.getinfo("DragonLandLevelMaker/README.txt").compress_size, compressed_size)
                self.assertEqual(after.read("DragonLandLevelMaker/" + guard), b"guarded editor source")

    def test_stale_bundle_route_is_rejected(self):
        rows = [{"path": "Converted_PC_Bundles/dragons/DragonFire.assetBundle", "sha256": "a" * 64}]
        route = "dragons/DragonFire.assetBundle|" + "b" * 64 + "|dragons/DragonFire.assetBundle\n"
        with self.assertRaises(ValueError):
            validate_bundle_routes(rows, route.encode())
        self.assertEqual(validate_bundle_routes(rows, route.replace("b" * 64, "a" * 64).encode()), 1)

    def test_empty_unity_folders_survive_distribution(self):
        files = {"Assets/Empty.meta": b"fileFormatVersion: 2\nfolderAsset: yes\n",
                 "Assets/Populated.meta": b"folderAsset: yes\n",
                 "Assets/Populated/file.asset": b"data",
                 "Assets/file.asset.meta": b"fileFormatVersion: 2\n"}
        self.assertEqual(missing_asset_directories(files, files.__getitem__), ["Assets/Empty/"])
        files["Assets/Empty/"] = b""
        self.assertEqual(missing_asset_directories(files, files.__getitem__), [])


if __name__ == "__main__":
    unittest.main()
