<p align="center">
  <img src="docs/level-maker-cover.svg" alt="Dragon Land Level Maker" width="100%">
</p>

<p align="center"><strong>Build your own Dragon Land levels in the original Unity editor.</strong><br>
Create, arrange, preview, save and export custom levels with the game's local assets.</p>

<p align="center"><img src="docs/level-maker-preview.png" alt="A custom island level running in the Dragon Land Level Maker" width="100%"></p>

## Create and play locally

The Level Maker is an offline authoring project for Dragon Land. It provides the original level editing window, a large library of objects and environments, local gameplay preview, and scene bundle export. Play mode uses local project content and does not sign in to a player account or connect to a game server.

## Open the project

1. Install **Unity 5.6.7f1** with the **Windows Standalone Build Support** module.
2. Clone this private repository with Git LFS installed and initialized. The game bundles and converted textures use LFS.
3. Open this folder in Unity and let the first asset import finish. This is a large project; the first import may take tens of minutes. Later opens use Unity's local cache.
4. Open **Level Maker → Open Level Maker**. Choose a level or create a new one. Original levels stay protected; make an editable copy before changing a reference level.
5. Save user levels under `Assets/LevelMaker/UserLevels`. Choose **Play** in the Level Maker window to preview a level offline.

## Export a level

Open the **Export** tab, choose **Windows**, and build the scene bundle. Exports are written under `LevelMakerWork/Exports`. The Windows editor export path is verified. Bundles for other platforms and gameplay compatibility inside an external game still need platform-specific testing.

For collaboration, treat the saved `.unity` scene as the source of truth. AssetBundles are platform-specific build outputs, so keep the scene and its dependencies in source control and rebuild bundles for each target when needed. See [Tester scene handoff](docs/TESTER_SCENE_HANDOFF.md) for what testers should send.

The 244 catalogued converted source scenes are under `Assets/LevelMaker/ConvertedLevels`. The 38 local editable converted scenes and their conversion receipts are also included under `Assets/LevelMaker/UserLevels/Converted`. Three saved level examples are under `Assets/LevelMaker/UserLevels/Published`. Local recovery and build-staging data stay excluded.

The editor shows progress while it opens, copies, saves, prepares and exports levels. Unity 5.6 may still log legacy lighting or scene cleanup warnings for original content.

## Project contents

- `Assets/` — editor tools, source code, scenes, gameplay resources and authoring libraries
- `Converted_PC_Bundles/` — manifest-selected local game bundles
- `ProjectSettings/` — Unity 5.6.7f1 project settings
- `LevelMakerWork/ConvertedLevels/` — scene and object catalogs
- `MANIFEST.json` — SHA-256 inventory for the packaged project
- `release_tools/` — offline verification and release packaging tools

## Keep the project private

This repository is private. The project contains Dragon Land game assets and is intended for authorized project collaborators. Do not change repository visibility or redistribute these assets without the owner's permission. No separate asset redistribution license is included.

---

<p align="center"><sub>Dragon Land Level Maker · Unity 5.6.7f1 · Offline authoring</sub></p>
