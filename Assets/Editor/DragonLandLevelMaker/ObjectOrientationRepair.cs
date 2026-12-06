using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace DragonLand.LevelMaker
{
    internal static class ObjectOrientationRepair
    {
        [Serializable] sealed class Recovery {public string[] prefabs;}
        internal static void FaceForward(DL_LevelMakerElement element)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !Paths.UserScene(element.gameObject.scene.path))throw new InvalidOperationException("Change orientation in an editing copy outside Play.");
            Undo.RecordObject(element.transform,"Face forward");Undo.RecordObject(element,"Face forward");
            element.transform.rotation=ObjectFacing.Forward(element.gameObject,element.transform.rotation);
            element.orientationVersion=3;EditorSceneManager.MarkSceneDirty(element.gameObject.scene);
        }
        internal static void Restore(DL_LevelMakerElement element)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !Paths.UserScene(element.gameObject.scene.path))throw new InvalidOperationException("Restore orientation in an editing copy outside Play.");
            ObjectEntry entry=ObjectLibrary.Find(element.elementId);ObjectAppearance appearance=entry==null?null:ObjectLibrary.Appearance(entry,element.appearanceId);if(appearance==null || !appearance.hasDefaultRotation)return;
            Undo.RecordObject(element.transform,"Restore source orientation");Undo.RecordObject(element,"Restore source orientation");element.transform.localRotation=ObjectLibrary.NativeFacing(appearance);element.orientationVersion=2;EditorSceneManager.MarkSceneDirty(element.gameObject.scene);
        }
        [MenuItem("Level Maker/Repair old object orientations")]
        static void RepairMenu(){RepairLegacy();}
        internal static int RepairLegacy()
        {
            Scene scene=SceneManager.GetActiveScene();if(!Paths.UserScene(scene.path) || EditorApplication.isPlayingOrWillChangePlaymode)return 0;
            string path=Paths.Full("Assets/LevelMaker/Configuration/legacy-rotation-repairs.json");var recovered=new HashSet<string>(JsonUtility.FromJson<Recovery>(File.ReadAllText(path)).prefabs);int count=0;
            foreach(GameObject root in scene.GetRootGameObjects())foreach(DL_LevelMakerElement element in root.GetComponentsInChildren<DL_LevelMakerElement>(true))
            {
                if(element.orientationVersion!=1 || Quaternion.Angle(element.transform.localRotation,Quaternion.identity)>.001f)continue;
                ObjectEntry entry=ObjectLibrary.Find(element.elementId);ObjectAppearance appearance=entry==null?null:ObjectLibrary.Appearance(entry,element.appearanceId);
                if(appearance!=null && recovered.Contains(appearance.prefab) && Quaternion.Angle(ObjectLibrary.NativeFacing(appearance),Quaternion.identity)>.01f){Restore(element);count++;}
            }
            return count;
        }
    }
}
