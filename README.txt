Dragon Land Level Maker - offline authoring release
Unity version: 5.6.7f1

SETUP
1. Extract the complete DragonLandLevelMaker folder to a local writable folder.
   Use a short path, such as C:\DLTools, for this older Unity version.
   Keep Assets, ProjectSettings, Converted_PC_Bundles and LevelMakerWork together.
2. Open that extracted folder in Unity 5.6.7f1 and allow the first import to finish.
   This is a large project: the first import can take tens of minutes or longer.
   Later opens use Unity's local cache. Do not interrupt an active import.
3. Choose Level Maker > Open Level Maker. Select a level or create a new one.
   Original levels are protected; make an editing copy before changing them.
4. Use Play Level in the Level Maker window. Ordinary game-client startup is
   disabled. No account, server, Discord connection or API credentials are needed.
5. Save your levels under Assets/LevelMaker/UserLevels. Outputs are under
   LevelMakerWork/Exports. Exporting requires the matching Unity target module.
   Progress windows show the current stage while opening, creating, copying,
   saving, preparing Play and exporting. Some Unity operations are synchronous;
   the progress indicator may pause while Unity completes a single stage.

OFFLINE BEHAVIOR
Gameplay uses the installed local data and bundles. Network HTTP, downloads and
Photon connections are blocked by this project's source policy. A missing local
resource produces an error; it never falls back to a game server.
The Unity Editor's own account, licensing and update services are controlled by
Unity, separately from this project's offline gameplay code.

WHAT IS INCLUDED
Authoring tools, original reference content, object/environment libraries, local
gameplay data, translations and manifest-selected Windows bundles. The package
contains no development server, player database, account sessions, push tokens,
environment files, developer backups, personal levels, caches or log history.

VALIDATION AND LIMITS
Runtime and Editor C# sources were checked against Unity 5.6.7f1 assemblies;
12 network-policy cases and 10 release-packaging tests passed. A separate clean
extraction was opened in the actual Unity Editor for functional testing. Creating
a level, placing a library object, saving and reopening preserved the scene.
Native offline Play, the goals screen, dragon movement and returning to editing
were exercised. Account login, storage, commands and analytics stayed inactive;
the runtime audit reported no full database reads or network attempts.
Windows export completed successfully and its bundle reopened with the expected
single scene. Offline leaderboard completion callbacks were checked after fixing
their attempt to use the disabled command service.
Closing and reopening preserved the saved scene. The ProGrids plugin's unsafe
garbage-collector cleanup was replaced with Unity lifecycle cleanup, fixing the
native MonoManager shutdown crash. An isolated original-plugin test reproduced
the error; the fixed plugin exited with code 0. The full editor also exited with
code 0 after two Play sessions and an assembly reload. A further full-project
restart and shutdown without test instrumentation also exited with code 0.
Play startup now closes its progress window before requesting Unity's script
reload.

Every distributed file is listed in MANIFEST.json with its SHA-256. The release
archive is reopened for a full content, credential, bundle and directory check.
Testing covers representative workflows, not every original level or platform.
Original assets can produce legacy realtime-lighting and scene-cleanup warnings
in Unity 5.6.7f1. Exported bundles still require testing in the intended game and
platform before claiming gameplay or visual compatibility.

SHARING
Share the verified release ZIP. Do not zip or publish the development workspace.
Keep your edited levels and generated reports private unless you intend to share
them. The manifest describes the original package, before first import or edits.
