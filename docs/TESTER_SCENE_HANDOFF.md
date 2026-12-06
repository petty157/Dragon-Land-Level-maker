# Tester scene handoff

The editable Unity scene is the handoff. A `.assetBundle` is a generated output for one platform; it is not a substitute for the scene if the level needs to be edited or rebuilt for other platforms.

The repository includes 38 editable converted-scene copies and their conversion receipts in `Assets/LevelMaker/UserLevels/Converted`, plus three saved examples in `Assets/LevelMaker/UserLevels/Published`. Put reviewed tester scenes in `Published` so collaborators can open them from Level Maker and build bundles from the shared source. The catalogued converted source scenes are also available under `Assets/LevelMaker/ConvertedLevels`.

## Before testing

1. Use the same repository revision and **Unity 5.6.7f1** as the project. Install the build support module for any platform you need to export.
2. Open **Level Maker → Open Level Maker** and use **Save a separate copy** before editing a reference level. Save the copy under `Assets/LevelMaker/UserLevels` with a unique scene name.
3. Stop Play Mode and save the scene before handing it off.

## Send the editable level

Preferred: commit the level to a tester branch and open a pull request. Include:

- The `.unity` scene and its `.meta` file.
- The complete per-level folder, including `LightingData.asset` and its `.meta` when present.
- Any new or changed assets the scene uses, with their `.meta` files.

Keep the `.meta` files intact; Unity uses their GUIDs to reconnect scene references. Do not send only a screenshot or only an AssetBundle when the goal is to rebuild the level.

If a branch is not practical, select the scene in Unity's Project window and use **Assets → Export Package** with **Include dependencies** checked. Send that `.unitypackage` as transport; after importing it into this project revision, the actual `.unity` scene remains the editable source.

## Build platform bundles

After the scene is merged or imported, open it in the project and use the Level Maker **Export** tab. Choose a target and click **Save and export**. The available targets are **Windows**, **Windows64**, **Android**, and **iOS**; build each target separately, with its Unity 5.6.7f1 platform module installed. Outputs go under `LevelMakerWork/Exports` and can be regenerated from the scene.

Successful bundle creation confirms Unity completed that build. Test the bundle in the intended game/runtime separately before claiming gameplay compatibility.
