using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
namespace DragonLand.LevelMaker
{
    // Optimized 5.3 renderers can retain a hips pose with no exposed bones.
    // An unskinned preview needs the native Avatar's mesh node,
    // not that hips transform. Read its exact native default pose, without
    // rewriting the Avatar, prefab, mesh, or gameplay instance.
    internal static class NativeModelPreviewPose
    {
        static readonly Dictionary<string,Matrix4x4> poses=new Dictionary<string,Matrix4x4>();
        static readonly HashSet<string> missing=new HashSet<string>();
        static readonly PropertyInfo Inspector=typeof(SerializedObject).GetProperty("inspectorMode",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        static float Number(string body,string key)
        {
            Match m=Regex.Match(body,@"(?m)^\s+"+key+@":\s*([-+0-9.eE]+)");
            if(!m.Success)throw new IOException("Native model pose coordinate missing: "+key);
            return Single.Parse(m.Groups[1].Value,CultureInfo.InvariantCulture);
        }
        static Vector3 Vector(string body){return new Vector3(Number(body,"x"),Number(body,"y"),Number(body,"z"));}
        internal static bool TryMatrix(SkinnedMeshRenderer skin,out Matrix4x4 matrix)
        {
            matrix=skin.transform.localToWorldMatrix;
            if(skin.bones.Length!=0 || skin.sharedMesh==null || skin.sharedMesh.bindposes.Length==0)return false;
            Animator animator=null;for(Transform parent=skin.transform;parent!=null && animator==null;parent=parent.parent)animator=parent.GetComponent<Animator>();if(animator==null)return false;
            string prefab=AssetDatabase.GetAssetPath(animator.gameObject);if(String.IsNullOrEmpty(prefab))return false;
            string yaml=File.ReadAllText(Paths.Full(prefab));
            MatchCollection models=Regex.Matches(yaml,@"(?ms)^--- !u!95 &(-?\d+)\r?\nAnimator:\r?\n(.*?)(?=^--- !u!|\z)");
            string model=null;
            if(models.Count==1)model=models[0].Groups[2].Value;
            else if(Inspector!=null)
            {
                SerializedObject serialized=new SerializedObject(animator);Inspector.SetValue(serialized,InspectorMode.Debug,null);
                SerializedProperty identity=serialized.FindProperty("m_LocalIdentfierInFile");
                if(identity!=null)foreach(Match candidate in models)if(Int64.Parse(candidate.Groups[1].Value,CultureInfo.InvariantCulture)==identity.longValue){model=candidate.Groups[2].Value;break;}
            }
            if(model==null)return false;
            Match reference=Regex.Match(model,@"(?m)^  m_Avatar:\s*\{[^}]*guid:\s*([a-fA-F0-9]{32})");
            if(!reference.Success)return false;
            string avatar=AssetDatabase.GUIDToAssetPath(reference.Groups[1].Value);
            if(String.IsNullOrEmpty(avatar) || !File.Exists(Paths.Full(avatar)))return false;
            string key=avatar+"|"+File.GetLastWriteTimeUtc(Paths.Full(avatar)).Ticks+"|"+skin.name;
            Matrix4x4 local;if(poses.TryGetValue(key,out local)){matrix=animator.transform.localToWorldMatrix*local;return true;}
            if(missing.Contains(key))return false;
            string data=File.ReadAllText(Paths.Full(avatar));
            // The node IDs and default-pose arrays share indices in the native Avatar.
            Match skeleton=Regex.Match(data,@"(?ms)^    m_AvatarSkeleton:\r?\n(.*?)(?=^    m_[A-Za-z]|\z)");
            Match defaults=Regex.Match(data,@"(?ms)^    m_DefaultPose:\r?\n(.*?)(?=^    m_[A-Za-z]|\z)");
            Match names=Regex.Match(data,@"(?ms)^  m_TOS:\r?\n(.*?)(?=^  m_[A-Za-z]|\z)");
            if(!skeleton.Success || !defaults.Success || !names.Success){missing.Add(key);return false;}
            string relative=AnimationUtility.CalculateTransformPath(skin.transform,animator.transform);
            uint id=0;int matches=0;
            foreach(Match name in Regex.Matches(names.Groups[1].Value,@"(?m)^    (\d+):[ \t]*([^\r\n]*)"))
                if(name.Groups[2].Value.Trim()==relative){id=UInt32.Parse(name.Groups[1].Value,CultureInfo.InvariantCulture);matches++;}
            if(matches!=1){missing.Add(key);return false;}
            Match ids=Regex.Match(skeleton.Groups[1].Value,@"(?m)^        m_ID:\s*([a-fA-F0-9]+)");
            MatchCollection parents=Regex.Matches(skeleton.Groups[1].Value,@"(?m)^        - m_ParentId:\s*(-?\d+)");
            MatchCollection values=Regex.Matches(defaults.Groups[1].Value,@"(?ms)^        - t:\r?\n(.*?)(?=^        - t:|\z)");
            if(!ids.Success || ids.Groups[1].Value.Length!=parents.Count*8 || parents.Count!=values.Count)throw new IOException("Native model skeleton/pose arrays differ: "+avatar);
            Matrix4x4[] world=new Matrix4x4[parents.Count];int found=-1;
            for(int i=0;i<world.Length;i++)
            {
                string body=values[i].Groups[1].Value;
                Match t=Regex.Match(body,@"(?ms)^(.*?)(?=^          q:)");
                Match q=Regex.Match(body,@"(?ms)^          q:\r?\n(.*?)(?=^          s:)");
                Match s=Regex.Match(body,@"(?ms)^          s:\r?\n(.*)");
                if(!t.Success || !q.Success || !s.Success)throw new IOException("Native model default transform missing: "+avatar);
                Vector3 v=Vector(q.Groups[1].Value);Matrix4x4 node=Matrix4x4.TRS(Vector(t.Groups[1].Value),new Quaternion(v.x,v.y,v.z,Number(q.Groups[1].Value,"w")),Vector(s.Groups[1].Value));
                int parent=Int32.Parse(parents[i].Groups[1].Value,CultureInfo.InvariantCulture);
                if(parent>=i || parent< -1)throw new IOException("Native model parent index invalid: "+avatar);
                world[i]=parent<0?node:world[parent]*node;
                string hex=ids.Groups[1].Value.Substring(i*8,8);uint hash=0;
                for(int b=0;b<4;b++)hash|=(uint)Byte.Parse(hex.Substring(b*2,2),NumberStyles.HexNumber,CultureInfo.InvariantCulture)<<(8*b);
                if(hash==id){if(found>=0)throw new IOException("Native model node is ambiguous: "+avatar);found=i;}
            }
            if(found<0){missing.Add(key);return false;}
            local=world[found];poses.Add(key,local);matrix=animator.transform.localToWorldMatrix*local;return true;
        }
    }
}
