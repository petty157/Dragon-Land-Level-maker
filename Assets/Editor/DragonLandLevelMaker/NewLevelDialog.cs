using UnityEditor;
using UnityEngine;
namespace DragonLand.LevelMaker
{
    internal sealed class NewLevelDialog : EditorWindow
    {
        string title = "My level";
        internal static void Show() { NewLevelDialog window = GetWindow<NewLevelDialog>(true,"New level",true); window.minSize = window.maxSize = new Vector2(340,120); }
        void OnGUI()
        {
            title = EditorGUILayout.TextField("Name",title);
            GUILayout.Label("Flat ground, water, one spawn and one finish.",EditorStyles.wordWrappedLabel);
            if(GUILayout.Button("Create",GUILayout.Height(30)))
                try { FreeLevelAuthoring.New(title); Close(); } catch(System.Exception error) { EditorUtility.DisplayDialog("New level",error.Message,"OK"); Debug.LogException(error); }
        }
    }
}
