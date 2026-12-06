using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace DragonLand.LevelMaker
{
    internal static class NativeGroundAppearance
    {
        static Texture2D BaseLayerMask()
        {
            string folder=ObjectLibrary.OwnedFolder()+"/GroundMasks",path=folder+"/base-layer.asset";
            Texture2D mask=AssetDatabase.LoadAssetAtPath<Texture2D>(path);if(mask!=null)return mask;
            if(System.IO.File.Exists(Paths.Full(path)))throw new System.IO.IOException("Ground mask could not be imported: "+path);
            System.IO.Directory.CreateDirectory(Paths.Full(folder));AssetDatabase.ImportAsset(folder,ImportAssetOptions.ForceSynchronousImport);
            mask=new Texture2D(2,2,TextureFormat.RGBA32,false,true);mask.name="Base layer mask";mask.SetPixels(new Color[]{Color.black,Color.black,Color.black,Color.black});mask.Apply();mask.wrapMode=TextureWrapMode.Clamp;mask.filterMode=FilterMode.Point;
            AssetDatabase.CreateAsset(mask,path);return mask;
        }
        // Transfer native UVs and vertex blending across different terrain meshes.
        // Authored vertices, triangles, collider and object transform remain intact.
        internal static void Apply(GameObject target,ObjectAppearance appearance)
        {
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(appearance.prefab);
            MeshFilter from=prefab==null?null:prefab.GetComponent<MeshFilter>(),to=target.GetComponent<MeshFilter>();
            if(from==null || to==null || from.sharedMesh==null || to.sharedMesh==null)throw new InvalidOperationException("Native ground geometry is unavailable.");
            Mesh source=from.sharedMesh,current=to.sharedMesh;
            if(!appearance.prefab.Contains("/ground/"))throw new InvalidOperationException("This ground appearance has not been recovered from native terrain yet.");
            Transform wall=prefab.transform.Find("Native wall");
            if(wall==null)throw new InvalidOperationException("Native wall appearance is unavailable.");
            Mesh side=wall.GetComponent<MeshFilter>().sharedMesh;
            Undo.IncrementCurrentGroup();Undo.SetCurrentGroupName("Change ground appearance");Undo.RegisterFullObjectHierarchyUndo(target,"Change ground appearance");
            Material[] palette=prefab.GetComponent<Renderer>().sharedMaterials;
            Material roof=new Material(palette[0]);
            // A free plate starts with the native base layer. A campaign mask is
            // a painted map of that entire level, not a reusable ground texture.
            if(roof.HasProperty("_MK"))roof.SetTexture("_MK",BaseLayerMask());
            if(roof.HasProperty("_ColorMask"))roof.SetTexture("_ColorMask",BaseLayerMask());
            palette[0]=roof;target.GetComponent<Renderer>().sharedMaterials=palette;
            try {ObjectLibrary.OwnAssets(target,true);}
            finally {UnityEngine.Object.DestroyImmediate(roof);}
            current=to.sharedMesh;Undo.RecordObject(current,"Change ground appearance");
            Vector3[] b=current.vertices,bn=current.normals;var roofs=new System.Collections.Generic.List<int>();var walls=new System.Collections.Generic.List<int>();
            for(int sub=0;sub<current.subMeshCount;sub++)
            {
                int[] triangles=current.GetTriangles(sub);for(int j=0;j<triangles.Length;j+=3)
                {
                    Vector3 normal=Vector3.Cross(b[triangles[j+1]]-b[triangles[j]],b[triangles[j+2]]-b[triangles[j]]).normalized;
                    var group=normal.y>.5f?roofs:walls;group.Add(triangles[j]);group.Add(triangles[j+1]);group.Add(triangles[j+2]);
                }
            }
            Vector3[][] vertices={source.vertices,side.vertices},normals={source.normals,side.normals};Vector2[][] textures={source.uv,side.uv},second={source.uv2,side.uv2};Color[][] shades={source.colors,side.colors};
            int[][][] parts={new int[source.subMeshCount][],new int[side.subMeshCount][]};for(int j=0;j<source.subMeshCount;j++)parts[0][j]=source.GetTriangles(j);for(int j=0;j<side.subMeshCount;j++)parts[1][j]=side.GetTriangles(j);
            Vector3[] a=vertices[0],n=normals[0];Vector2[] uv=textures[0],uv2=second[0];Color[] colors=shades[0];int[][] sections=parts[0];
            Vector2[] mapped=uv.Length==a.Length?new Vector2[b.Length]:null,mapped2=uv2.Length==a.Length?new Vector2[b.Length]:null;
            Color[] tinted=colors.Length==a.Length?new Color[b.Length]:null;Bounds bounds=current.bounds;
            for(int i=0;i<b.Length;i++)
            {
                int kind=bn.Length==b.Length && bn[i].y>.5f?0:1;a=vertices[kind];n=normals[kind];uv=textures[kind];uv2=second[kind];colors=shades[kind];sections=parts[kind];
                Vector3 p=b[i]-bounds.center;Vector3 size=bounds.size;p=new Vector3(p.x/Mathf.Max(.001f,size.x),p.y/Mathf.Max(.001f,size.y),p.z/Mathf.Max(.001f,size.z));
                float best=float.PositiveInfinity;int va=0,vb=0,vc=0;Vector3 weights=Vector3.right;
                for(int sub=0;sub<sections.Length;sub++)
                {
                    int[] triangles=sections[sub];
                    for(int j=0;j<triangles.Length;j+=3)
                    {
                        int x=triangles[j],y=triangles[j+1],z=triangles[j+2];Vector3 bary;Vector3 q=Closest(p,a[x],a[y],a[z],out bary);
                        float distance=(p-q).sqrMagnitude;
                        Vector3 normal=n.Length==a.Length?(n[x]*bary.x+n[y]*bary.y+n[z]*bary.z).normalized:Vector3.Cross(a[y]-a[x],a[z]-a[x]).normalized;
                        if(bn.Length==b.Length)distance+=(1-Mathf.Clamp01(Vector3.Dot(bn[i].normalized,normal)))*4;
                        if(distance<best){best=distance;va=x;vb=y;vc=z;weights=bary;}
                    }
                }
                if(mapped!=null && uv.Length==a.Length)mapped[i]=uv[va]*weights.x+uv[vb]*weights.y+uv[vc]*weights.z;
                if(mapped2!=null && uv2.Length==a.Length)mapped2[i]=uv2[va]*weights.x+uv2[vb]*weights.y+uv2[vc]*weights.z;
                if(tinted!=null)tinted[i]=colors.Length==a.Length?colors[va]*weights.x+colors[vb]*weights.y+colors[vc]*weights.z:Color.white;
            }
            if(mapped!=null)current.uv=mapped;if(mapped2!=null)current.uv2=mapped2;if(tinted!=null)current.colors=tinted;
            current.subMeshCount=2;current.SetTriangles(roofs.ToArray(),0);current.SetTriangles(walls.ToArray(),1);EditorUtility.SetDirty(current);EditorSceneManager.MarkSceneDirty(target.scene);
        }
        static Vector3 Closest(Vector3 p,Vector3 a,Vector3 b,Vector3 c,out Vector3 w)
        {
            Vector3 ab=b-a,ac=c-a,ap=p-a;float d1=Vector3.Dot(ab,ap),d2=Vector3.Dot(ac,ap);
            if(d1<=0&&d2<=0){w=new Vector3(1,0,0);return a;}
            Vector3 bp=p-b;float d3=Vector3.Dot(ab,bp),d4=Vector3.Dot(ac,bp);
            if(d3>=0&&d4<=d3){w=new Vector3(0,1,0);return b;}
            float vc=d1*d4-d3*d2;if(vc<=0&&d1>=0&&d3<=0){float t=d1/(d1-d3);w=new Vector3(1-t,t,0);return a+t*ab;}
            Vector3 cp=p-c;float d5=Vector3.Dot(ab,cp),d6=Vector3.Dot(ac,cp);
            if(d6>=0&&d5<=d6){w=new Vector3(0,0,1);return c;}
            float vb=d5*d2-d1*d6;if(vb<=0&&d2>=0&&d6<=0){float t=d2/(d2-d6);w=new Vector3(1-t,0,t);return a+t*ac;}
            float va=d3*d6-d5*d4;if(va<=0&&(d4-d3)>=0&&(d5-d6)>=0){float t=(d4-d3)/((d4-d3)+(d5-d6));w=new Vector3(0,1-t,t);return b+t*(c-b);}
            float denominator=va+vb+vc;if(Mathf.Abs(denominator)<1e-12f){w=new Vector3(1,0,0);return a;}
            float v=vb/denominator,u=vc/denominator;w=new Vector3(1-v-u,v,u);return a+ab*v+ac*u;
        }
    }
}
