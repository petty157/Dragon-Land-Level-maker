using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
namespace DragonLand.LevelMaker
{
    internal static class NativePrefabScriptReferences
    {
        // Old bundle DLL identifiers for the same installed classes and serialized
        // fields. Rebind only independent scene copies; plugin files stay untouched.
        internal static string Repair(string text)
        {
            string[] names={"pb_Entity","pb_Object"};string[] ids={"16342205","185759285"};
            foreach(string name in names)
            {
                int i=Array.IndexOf(names,name);string old="{fileID: "+ids[i]+", guid: f8baa9e7b58f11170058c82965bc58bb, type: 3}";
                if(!text.Contains(old))continue;
                string path="Assets/ProCore/ProBuilder/Classes/ClassesCore/"+name+".cs";
                MonoScript script=AssetDatabase.LoadAssetAtPath<MonoScript>(path);
                if(script==null || script.GetClass()==null || script.GetClass().Name!=name)throw new IOException("Installed native authoring class is unavailable: "+name);
                string required=name=="pb_Object"?"_quads":"_entityType";
                if(script.GetClass().GetField(required,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)==null)throw new IOException("Installed class has incompatible serialized fields: "+name);
                text=text.Replace(old,"{fileID: 11500000, guid: "+AssetDatabase.AssetPathToGUID(path)+", type: 3}");
            }
            return text;
        }
    }
}
