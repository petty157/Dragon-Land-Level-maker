using System;
using Object=UnityEngine.Object;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
namespace DragonLand.LevelMaker
{
    internal static class ObjectThumbnail
    {
        internal static Texture2D Cached(ObjectAppearance appearance)
        {
            string folder=System.IO.Path.Combine(Paths.Work,"ThumbnailCache/v13");System.IO.Directory.CreateDirectory(folder);
            string signature=appearance.prefab+"|"+AssetDatabase.GetAssetDependencyHash(appearance.prefab).ToString()+"|"+System.IO.File.GetLastWriteTimeUtc(Paths.Full(appearance.prefab)).Ticks+"|"+ObjectLibrary.NativeFacing(appearance).ToString("F7");
            string key;using(var sha=System.Security.Cryptography.SHA256.Create())key=BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(signature))).Replace("-","");
            string path=System.IO.Path.Combine(folder,key+".png");
            if(System.IO.File.Exists(path))
            {
                Texture2D saved=new Texture2D(2,2,TextureFormat.RGBA32,false);saved.hideFlags=HideFlags.HideAndDontSave;
                if(saved.LoadImage(System.IO.File.ReadAllBytes(path)))return saved;UnityEngine.Object.DestroyImmediate(saved);
            }
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(appearance.prefab);
            Texture2D rendered=prefab==null?null:Render(prefab,ObjectLibrary.NativeFacing(appearance));
            if(rendered!=null)System.IO.File.WriteAllBytes(path,rendered.EncodeToPNG());return rendered;
        }
        struct Part { internal Mesh mesh; internal Matrix4x4 matrix; internal Material[] materials; }
        static Transform CloneTransforms(Transform original,Transform parent,Dictionary<Transform,Transform> map)
        {
            GameObject go=new GameObject(original.name);go.hideFlags=HideFlags.HideAndDontSave;Transform clone=go.transform;clone.SetParent(parent,false);
            clone.localPosition=original.localPosition;clone.localRotation=original.localRotation;clone.localScale=original.localScale;map.Add(original,clone);
            foreach(Transform child in original)CloneTransforms(child,clone,map);return clone;
        }
        static Mesh AnimatedPreview(SkinnedMeshRenderer source)
        {
            Animator original=source.GetComponentInParent<Animator>();if(original==null || original.avatar==null)return null;
            var transforms=new Dictionary<Transform,Transform>();Transform clone=CloneTransforms(original.transform,null,transforms);
            clone.position=original.transform.position;clone.rotation=original.transform.rotation;clone.localScale=original.transform.lossyScale;
            Mesh result=null;
            try
            {
                SkinnedMeshRenderer skin=transforms[source.transform].gameObject.AddComponent<SkinnedMeshRenderer>();skin.sharedMesh=source.sharedMesh;skin.quality=source.quality;
                Transform[] sourceBones=source.bones,previewBones=new Transform[sourceBones.Length];
                for(int i=0;i<sourceBones.Length;i++)if(sourceBones[i]!=null && !transforms.TryGetValue(sourceBones[i],out previewBones[i]))return null;
                skin.bones=previewBones;Transform previewRoot;if(source.rootBone!=null && transforms.TryGetValue(source.rootBone,out previewRoot))skin.rootBone=previewRoot;
                RuntimeAnimatorController graph=original.runtimeAnimatorController;
                while(graph is AnimatorOverrideController)graph=((AnimatorOverrideController)graph).runtimeAnimatorController;
                if(graph!=null)foreach(Object asset in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(graph)))if(asset is StateMachineBehaviour)return null;
                Animator animator=clone.gameObject.AddComponent<Animator>();animator.avatar=original.avatar;animator.runtimeAnimatorController=original.runtimeAnimatorController;animator.applyRootMotion=false;animator.fireEvents=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;animator.Rebind();animator.Update(0);AnimatorUtility.DeoptimizeTransformHierarchy(clone.gameObject);
                // Only an animation graph without script behaviours is sampled.
                // No MonoBehaviour or animation event runs in this preview.
                result=new Mesh();result.hideFlags=HideFlags.HideAndDontSave;skin.BakeMesh(result);
                Matrix4x4 correction=source.transform.worldToLocalMatrix*skin.transform.localToWorldMatrix;
                Vector3[] points=result.vertices,normals=result.normals;Matrix4x4 normal=correction.inverse.transpose;
                for(int i=0;i<points.Length;i++){points[i]=correction.MultiplyPoint3x4(points[i]);if(normals.Length==points.Length)normals[i]=normal.MultiplyVector(normals[i]).normalized;}
                result.vertices=points;if(normals.Length==points.Length)result.normals=normals;result.RecalculateBounds();return result;
            }
            catch{if(result!=null)Object.DestroyImmediate(result);throw;}
            finally{Object.DestroyImmediate(clone.gameObject);}
        }
        static void Influence(int index,float weight,Vector3 point,Vector3 normal,Vector3 tangent,Matrix4x4[] matrices,Matrix4x4[] normals,ref Vector3 p,ref Vector3 n,ref Vector3 t,ref float total)
        {
            if(weight<=0)return;
            if(index<0 || index>=matrices.Length)throw new InvalidOperationException("Invalid native preview skin index");
            p+=matrices[index].MultiplyPoint3x4(point)*weight;n+=normals[index].MultiplyVector(normal)*weight;t+=matrices[index].MultiplyVector(tangent)*weight;total+=weight;
        }
        static Mesh BakePreview(SkinnedMeshRenderer source)
        {
            // Persistent prefab bones are not a live Animator skeleton. Skin the
            // native bind poses explicitly instead of asking Unity to bake one.
            Mesh native=source.sharedMesh,mesh=Object.Instantiate(native);mesh.hideFlags=HideFlags.HideAndDontSave;
            try
            {
                Transform[] bones=source.bones;Matrix4x4[] poses=native.bindposes;
                if(poses.Length<bones.Length)throw new InvalidOperationException("Incomplete native bind poses: "+source.name);
                Matrix4x4[] matrices=new Matrix4x4[bones.Length],normalMatrices=new Matrix4x4[bones.Length];
                for(int i=0;i<bones.Length;i++)
                {
                    if(bones[i]==null)throw new InvalidOperationException("Missing native preview bone: "+source.name);
                    matrices[i]=source.transform.worldToLocalMatrix*bones[i].localToWorldMatrix*poses[i];normalMatrices[i]=matrices[i].inverse.transpose;
                }
                Vector3[] vertices=native.vertices,normals=native.normals;Vector4[] tangents=native.tangents;BoneWeight[] weights=native.boneWeights;
                if(weights.Length!=vertices.Length)throw new InvalidOperationException("Incomplete native skin weights: "+source.name);
                for(int v=0;v<vertices.Length;v++)
                {
                    BoneWeight w=weights[v];
                    Vector3 point=vertices[v],normal=normals.Length==vertices.Length?normals[v]:Vector3.zero,tangent=tangents.Length==vertices.Length?(Vector3)tangents[v]:Vector3.zero;
                    Vector3 p=Vector3.zero,n=Vector3.zero,t=Vector3.zero;float total=0;
                    Influence(w.boneIndex0,w.weight0,point,normal,tangent,matrices,normalMatrices,ref p,ref n,ref t,ref total);
                    Influence(w.boneIndex1,w.weight1,point,normal,tangent,matrices,normalMatrices,ref p,ref n,ref t,ref total);
                    Influence(w.boneIndex2,w.weight2,point,normal,tangent,matrices,normalMatrices,ref p,ref n,ref t,ref total);
                    Influence(w.boneIndex3,w.weight3,point,normal,tangent,matrices,normalMatrices,ref p,ref n,ref t,ref total);
                    if(total>0){vertices[v]=p/total;if(normals.Length==vertices.Length)normals[v]=n.normalized;if(tangents.Length==vertices.Length)tangents[v]=new Vector4(t.normalized.x,t.normalized.y,t.normalized.z,tangents[v].w);}
                }
                mesh.vertices=vertices;if(normals.Length==vertices.Length)mesh.normals=normals;if(tangents.Length==vertices.Length)mesh.tangents=tangents;mesh.boneWeights=new BoneWeight[0];mesh.bindposes=new Matrix4x4[0];mesh.RecalculateBounds();return mesh;
            }
            catch {Object.DestroyImmediate(mesh);throw;}
        }
        internal static Texture2D Render(GameObject prefab,Quaternion facing)
        {
            facing=ObjectFacing.PreviewForward(prefab,facing);
            var baked=new List<Mesh>();var parts=new List<Part>();Bounds bounds=new Bounds();bool haveBounds=false;
            Matrix4x4 pose=Matrix4x4.TRS(Vector3.zero,facing,Vector3.one)*prefab.transform.worldToLocalMatrix;
            try
            {
            GameObject visible=prefab;DL_LevelMakerElement marker=prefab.GetComponent<DL_LevelMakerElement>();bool bossPreview=marker!=null && marker.elementId.StartsWith("native_boss_ep",StringComparison.Ordinal);
            if(bossPreview)
                foreach(BossPresentationDialogEffect effect in prefab.GetComponentsInChildren<BossPresentationDialogEffect>(true))if(effect.Boss!=null){visible=effect.Boss.gameObject;break;}
            if(bossPreview && (marker.elementId=="native_boss_ep2" || marker.elementId=="native_boss_ep11"))
                for(Transform parent=visible.transform;parent!=null;parent=parent.parent)if(parent.name=="Boss_WormMomHead"){visible=parent.gameObject;break;}
            foreach(Renderer renderer in (bossPreview?prefab:visible).GetComponentsInChildren<Renderer>(true))
            {
                bool inside=renderer.transform==visible.transform || renderer.transform.IsChildOf(visible.transform);
                if(!inside)
                {
                    // Worm meshes live beside the actor; their bones are attached
                    // to its head/body transforms. The actor itself has no visible mesh.
                    SkinnedMeshRenderer linked=renderer as SkinnedMeshRenderer;bool bound=false;
                    if(linked!=null)foreach(Transform bone in linked.bones)if(bone!=null && (bone==visible.transform || bone.IsChildOf(visible.transform))){bound=true;break;}
                    if(!bound)continue;
                }
                bool active=renderer.enabled && renderer.GetComponent<DisableMesh>()==null && renderer.GetComponent<InvisibleShader>()==null;
                Transform stop=bossPreview?(inside?visible.transform.parent:prefab.transform):null;
                for(Transform t=renderer.transform;t!=null && t!=stop;t=t.parent)if((!bossPreview || t!=visible.transform) && !t.gameObject.activeSelf)active=false;
                if(!active)continue;
                MeshFilter filter=renderer.GetComponent<MeshFilter>();SkinnedMeshRenderer skin=renderer as SkinnedMeshRenderer;
                Mesh mesh=filter!=null?filter.sharedMesh:skin!=null?skin.sharedMesh:null;if(mesh==null)continue;
                bool posedMesh=false;
                if(skin!=null)
                {
                    Mesh posed=AnimatedPreview(skin);if(posed==null && skin.bones.Length>0)posed=BakePreview(skin);
                    if(posed!=null){baked.Add(posed);mesh=posed;posedMesh=true;}
                }
                Matrix4x4 nativePose;
                Matrix4x4 matrix=pose*(!posedMesh && skin!=null && NativeModelPreviewPose.TryMatrix(skin,out nativePose)?nativePose:renderer.transform.localToWorldMatrix);
                parts.Add(new Part {mesh=mesh,matrix=matrix,materials=renderer.sharedMaterials});
                Bounds local=mesh.bounds;
                for(int corner=0;corner<8;corner++)
                {
                    Vector3 v=matrix.MultiplyPoint3x4(local.center+Vector3.Scale(local.extents,new Vector3((corner&1)==0?-1:1,(corner&2)==0?-1:1,(corner&4)==0?-1:1)));
                    if(!haveBounds){bounds=new Bounds(v,Vector3.zero);haveBounds=true;}else bounds.Encapsulate(v);
                }
            }
            if(!haveBounds)return null;
            var preview=new PreviewRenderUtility();
            try
            {
                preview.BeginStaticPreview(new Rect(0,0,128,128));
                float radius=Mathf.Max(.1f,bounds.extents.magnitude);
                Camera camera=preview.m_Camera;camera.orthographic=true;camera.orthographicSize=radius*1.12f;
                camera.nearClipPlane=.01f;camera.farClipPlane=radius*10+10;
                camera.transform.rotation=Quaternion.Euler(25,145,0);camera.transform.position=bounds.center-camera.transform.forward*(radius*3+1);
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.16f,.18f,.2f,1);
                preview.m_Light[0].intensity=1.3f;preview.m_Light[0].transform.rotation=Quaternion.Euler(40,145,0);
                preview.m_Light[1].intensity=.7f;preview.m_Light[1].transform.rotation=Quaternion.Euler(340,-35,0);
                foreach(Part part in parts)for(int i=0;i<part.mesh.subMeshCount && i<part.materials.Length;i++)
                    if(part.materials[i]!=null)preview.DrawMesh(part.mesh,part.matrix,part.materials[i],i);
                camera.Render();Texture2D result=preview.EndStaticPreview();result.hideFlags=HideFlags.HideAndDontSave;return result;
            }
            finally {preview.Cleanup();}
            }
            finally{foreach(Mesh mesh in baked)Object.DestroyImmediate(mesh);}
        }
    }
}
