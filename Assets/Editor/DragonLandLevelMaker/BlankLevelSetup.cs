using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace DragonLand.LevelMaker
{
    internal static class BlankLevelSetup
    {
        [Serializable] internal sealed class NativeSupport
        {
            public string sourceScene,groundPrefab,groundSource,groundSourceSha256;
            public Quaternion cameraRotation,groundRotation;
            public int cameraLayer;
            public float cameraDistance,timeTransitionCameraDistance,speed,speedX,elasticity,elasticityTransition,elasticityHeight,tiltDegrees,OffsetHeight;
        }
        static NativeSupport support;
        internal static NativeSupport Support { get { if(support==null)support=JsonUtility.FromJson<NativeSupport>(File.ReadAllText(Paths.Full("Assets/LevelMaker/Configuration/blank-native-support.json")));return support; } }
        internal static void Ensure(DL_LevelMakerLevel level, bool repairGround)
        {
            if(level==null || !Paths.UserScene(level.gameObject.scene.path) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(level.setupVersion>=1 && (!repairGround || level.groundGeometryVersion>=1)){EnsureWater(level);return;}
            Undo.IncrementCurrentGroup();Undo.SetCurrentGroupName("Repair blank level setup");Undo.RegisterFullObjectHierarchyUndo(level.gameObject,"Repair blank level setup");
            // Imported campaign volumes retain their original bounds. A free level needs one unrestricted native volume.
            foreach(CameraVolume old in level.GetComponentsInChildren<CameraVolume>(true))
                if(old.name!="Free level camera area") { old.enabled=false;Collider collider=old.GetComponent<Collider>();if(collider!=null)collider.enabled=false; }
            Transform area=level.transform.Find("Free level camera area");
            if(area==null)
            {
                GameObject go=new GameObject("Free level camera area");Undo.RegisterCreatedObjectUndo(go,"Add native camera area");go.transform.SetParent(level.transform,false);go.layer=Support.cameraLayer;
                BoxCollider volume=go.AddComponent<BoxCollider>();volume.isTrigger=true;volume.size=Vector3.one*10000;
                CameraVolume native=go.AddComponent<CameraVolume>();native.TypeVolumeCamera=CameraVolume.StateCameraVolume.ADVENTURE;
                native.cameraDistance=Support.cameraDistance;native.timeTransitionCameraDistance=Support.timeTransitionCameraDistance;native.speed=Support.speed;native.speedX=Support.speedX;
                native.elasticity=Support.elasticity;native.elasticityTransition=Support.elasticityTransition;native.elasticityHeight=Support.elasticityHeight;native.OffsetHeight=Support.OffsetHeight;native.tiltDegrees=Support.tiltDegrees;
                GameObject direction=new GameObject("Camera direction");direction.transform.SetParent(go.transform,false);direction.transform.rotation=Support.cameraRotation;
            }
            EnsureWater(level);
            if(repairGround && level.groundGeometryVersion<1) RepairGround(level);
            foreach(DL_LevelMakerElement element in level.GetComponentsInChildren<DL_LevelMakerElement>(true))
                if(element.orientationVersion==0)
                {
                    ObjectEntry entry=ObjectLibrary.Find(element.elementId);ObjectAppearance appearance=entry==null?null:ObjectLibrary.Appearance(entry,element.appearanceId);
                    // Retain manually rotated instances. Only repair the old identity default.
                    if(appearance!=null && appearance.hasDefaultRotation && Quaternion.Angle(element.transform.localRotation,Quaternion.identity)<.001f)element.transform.localRotation=ObjectLibrary.NativeFacing(appearance);
                    element.orientationVersion=1;
                }
            level.setupVersion=1;EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
        }
        internal static void EnsureWater(DL_LevelMakerLevel level)
        {
            if(level.water==null)return;
            Transform trigger=level.water.Find("Water death area");
            if(trigger==null)
            {
                GameObject go=new GameObject("Water death area");go.transform.SetParent(level.water,false);go.layer=LayerMask.NameToLayer("Triggers");
                BoxCollider collider=go.AddComponent<BoxCollider>();collider.isTrigger=true;collider.size=new Vector3(200000,2000,200000);collider.center=new Vector3(0,-1000,0);
                go.AddComponent<ResetPlayer>();
            }
            // The stock sea can carry a scaled transform. Keep the death surface at its world height.
            trigger=level.water.Find("Water death area");trigger.position=new Vector3(0,level.water.position.y,0);trigger.rotation=Quaternion.identity;
            Vector3 parentScale=trigger.parent.lossyScale;
            if(Mathf.Abs(parentScale.x)<.0001f || Mathf.Abs(parentScale.y)<.0001f || Mathf.Abs(parentScale.z)<.0001f)throw new InvalidOperationException("Water cannot use a zero scale.");
            trigger.localScale=new Vector3(1/Mathf.Abs(parentScale.x),1/Mathf.Abs(parentScale.y),1/Mathf.Abs(parentScale.z));
        }
        internal static GameObject CreateGround(Transform parent)
        {
            GameObject ground=new GameObject("Ground");ground.transform.SetParent(parent,false);ground.transform.localPosition=new Vector3(0,-1.5f,0);ground.transform.localScale=new Vector3(30,3,20);
            ground.AddComponent<MeshFilter>();ground.AddComponent<MeshRenderer>();ground.AddComponent<BoxCollider>();SetNativePlate(ground);return ground;
        }
        static void RepairGround(DL_LevelMakerLevel level)
        {
            GameObject ground=null;foreach(Transform t in level.GetComponentsInChildren<Transform>(true))if(t.name=="Ground"){ground=t.gameObject;break;}
            if(ground==null)throw new InvalidOperationException("The blank level has no ground.");
            Vector3 scale=ground.transform.localScale;
            // Keep the user's width, depth, position and rotation. Increase only the untouched one-unit default thickness.
            if(Mathf.Abs(Mathf.Abs(scale.y)-1)<.001f)
            {
                float oldHeight=scale.y;scale.y=Mathf.Sign(scale.y)*3;ground.transform.localPosition-=ground.transform.localRotation*Vector3.up*((scale.y-oldHeight)*.5f);ground.transform.localScale=scale;
            }
            SetNativePlate(ground);ObjectLibrary.OwnAssets(ground);level.groundGeometryVersion=1;level.groundAppearance="ground_ep1";
        }
        static void SetNativePlate(GameObject ground)
        {
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Support.groundPrefab);if(prefab==null)throw new IOException("Authentic Episode 1 grass platform is missing.");
            MeshFilter source=prefab.GetComponentInChildren<MeshFilter>(true);Renderer renderer=source==null?null:source.GetComponent<Renderer>();
            if(source==null || source.sharedMesh==null || renderer==null)throw new IOException("Authentic grass platform geometry is missing.");
            Mesh mesh=UnityEngine.Object.Instantiate(source.sharedMesh);mesh.name="Episode 1 grass and rock baseplate";
            Matrix4x4 native=Matrix4x4.TRS(Vector3.zero,Support.groundRotation,Vector3.one)*source.transform.localToWorldMatrix;
            Vector3[] vertices=mesh.vertices;Bounds bounds=new Bounds(native.MultiplyPoint3x4(vertices[0]),Vector3.zero);
            foreach(Vector3 v in vertices)bounds.Encapsulate(native.MultiplyPoint3x4(v));
            if(bounds.size.x<.001f || bounds.size.y<.001f || bounds.size.z<.001f)throw new InvalidOperationException("Source grass platform has no thickness.");
            Vector3 size=bounds.size;
            for(int i=0;i<vertices.Length;i++){Vector3 v=native.MultiplyPoint3x4(vertices[i])-bounds.center;vertices[i]=new Vector3(v.x/size.x,v.y/size.y,v.z/size.z);}
            mesh.vertices=vertices;mesh.RecalculateNormals();mesh.RecalculateBounds();
            ground.GetComponent<MeshFilter>().sharedMesh=mesh;ground.GetComponent<MeshRenderer>().sharedMaterials=renderer.sharedMaterials;ground.layer=LayerMask.NameToLayer("Ground");
            BoxCollider box=ground.GetComponent<BoxCollider>();if(box==null)box=ground.AddComponent<BoxCollider>();box.center=Vector3.zero;box.size=Vector3.one;box.isTrigger=false;
        }
        [MenuItem("Level Maker/Repair current blank level")]
        internal static void RepairCurrent()
        { DL_LevelMakerLevel level=FreeLevelAuthoring.Settings(SceneManager.GetActiveScene());if(level==null)throw new InvalidOperationException("Open a free level first.");Ensure(level,true);LevelMakerSceneNavigation.ResetPerspective(); }
    }
}
