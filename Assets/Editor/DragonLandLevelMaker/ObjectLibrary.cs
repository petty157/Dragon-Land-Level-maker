using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace DragonLand.LevelMaker
{
    [Serializable] internal class ObjectAppearance
    {
        public string id, label, prefab, sourceScene, sourceBundle, sourceSha256, signature, unavailableReason;
        public int episode;
        public bool hasDefaultRotation;
        public Quaternion defaultRotation;
    }
    [Serializable] internal class ObjectEntry
    {
        public string id, label, category, signature, aliasOf;
        public List<ObjectAppearance> appearances = new List<ObjectAppearance>();
    }
    [Serializable] internal class ObjectCatalog
    {
        public string generation, template;
        public List<ObjectEntry> objects = new List<ObjectEntry>();
        public List<ObjectAppearance> surfaces = new List<ObjectAppearance>();
        public List<ObjectAppearance> water = new List<ObjectAppearance>();
        public List<string> blocked = new List<string>();
        public int processedScenes, totalScenes, signatureVersion;
    }
    internal static class ObjectLibrary
    {
        internal const string Root = "Assets/LevelMaker/ObjectLibrary";
        internal const string CatalogPath = Root + "/catalog.json";
        static ObjectCatalog catalog;
        static DateTime modified;
        static double nextRead;
        static readonly Dictionary<string,ObjectEntry> byId=new Dictionary<string,ObjectEntry>();
        static readonly Dictionary<ObjectEntry,List<ObjectAppearance>> usable=new Dictionary<ObjectEntry,List<ObjectAppearance>>();
        internal static void Invalidate(){nextRead=0;modified=DateTime.MinValue;}
        internal static ObjectCatalog Read()
        {
            if(catalog!=null && EditorApplication.timeSinceStartup<nextRead)return catalog;
            nextRead=EditorApplication.timeSinceStartup+1;
            string path = Paths.Full(CatalogPath);
            if (!File.Exists(path)){catalog=null;byId.Clear();usable.Clear();return null;}
            DateTime stamp = File.GetLastWriteTimeUtc(path);
            if (catalog == null || stamp != modified)
            {
                catalog = JsonUtility.FromJson<ObjectCatalog>(File.ReadAllText(path)); modified = stamp;
                byId.Clear();usable.Clear();foreach(ObjectEntry entry in catalog.objects)byId.Add(entry.id,entry);
            }
            return catalog;
        }
        internal static List<ObjectAppearance> UsableAppearances(ObjectEntry entry)
        { List<ObjectAppearance> list;if(!usable.TryGetValue(entry,out list)){list=entry.appearances.FindAll(a=>String.IsNullOrEmpty(a.unavailableReason));usable.Add(entry,list);}return list; }
        internal static ObjectEntry Find(string id)
        {
            if(Read()==null)return null;ObjectEntry entry,canonical;if(id==null || !byId.TryGetValue(id,out entry))return null;
            return !String.IsNullOrEmpty(entry.aliasOf) && byId.TryGetValue(entry.aliasOf,out canonical)?canonical:entry;
        }
        internal static ObjectAppearance Appearance(ObjectEntry entry, string id)
        {
            foreach (ObjectAppearance appearance in entry.appearances) if (appearance.id == id) return appearance;
            ObjectCatalog data = Read();
            if (data != null) foreach (ObjectEntry alias in data.objects) if (alias.aliasOf == entry.id)
                foreach (ObjectAppearance legacy in alias.appearances) if (legacy.id == id)
                    return entry.appearances.Find(a => a.signature == legacy.signature) ?? legacy;
            return entry.appearances.Count > 0 ? entry.appearances[0] : null;
        }
        internal static string OwnedFolder()
        {
            string scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
            if (!Paths.UserScene(scene)) throw new InvalidOperationException("Open an editing copy before adding objects.");
            string id = AssetDatabase.AssetPathToGUID(scene); if (id.Length == 0) throw new IOException("Save the editing scene first.");
            string folder = "Assets/LevelMaker/UserAssets/" + id;
            if(!AssetDatabase.IsValidFolder(folder)){Directory.CreateDirectory(Paths.Full(folder));AssetDatabase.ImportAsset(folder,ImportAssetOptions.ForceSynchronousImport);}
            return folder;
        }
        internal static Quaternion NativeFacing(ObjectAppearance appearance)
        {
            Quaternion q=appearance.defaultRotation;
            float length=q.x*q.x+q.y*q.y+q.z*q.z+q.w*q.w;
            if(!appearance.hasDefaultRotation || length<.5f) return Quaternion.identity;
            float n=Mathf.Sqrt(length); return new Quaternion(q.x/n,q.y/n,q.z/n,q.w/n);
        }
        static readonly Dictionary<string,Texture> ownedTextures=new Dictionary<string,Texture>();
        static void PrepareTextures(Renderer[] renderers,string levelFolder)
        {
            var textures=new HashSet<Texture>();var imports=new HashSet<string>();var materials=new HashSet<Material>();
            foreach(Renderer renderer in renderers)foreach(Material material in renderer.sharedMaterials)
                if(material!=null && material.shader!=null && materials.Add(material))
                    for(int p=0;p<ShaderUtil.GetPropertyCount(material.shader);p++)if(ShaderUtil.GetPropertyType(material.shader,p)==ShaderUtil.ShaderPropertyType.TexEnv)
                    {Texture texture=material.GetTexture(ShaderUtil.GetPropertyName(material.shader,p));if(texture!=null)textures.Add(texture);}
            foreach(Texture texture in textures)
            {
                string source=AssetDatabase.GetAssetPath(texture);if(!source.StartsWith("Assets/",StringComparison.Ordinal) || source.StartsWith(levelFolder+"/",StringComparison.Ordinal))continue;
                Texture resolved=ResolveTextureSource(texture);string key=TextureKey(resolved,levelFolder);Texture existing;
                if(ownedTextures.TryGetValue(key,out existing) && existing!=null)continue;
                bool created;string path=CopyTextureFile(resolved,levelFolder,out created);if(created)imports.Add(path);
            }
            if(imports.Count>1)
            {
                // Queue file imports together. No material/mesh serialization or
                // asset loading occurs under the import lock; Stop is guaranteed.
                AssetDatabase.StartAssetEditing();
                try{foreach(string path in imports)AssetDatabase.ImportAsset(path);}
                finally{AssetDatabase.StopAssetEditing();}
            }
            else foreach(string path in imports)AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            foreach(Texture texture in textures)OwnTexture(texture,levelFolder);
        }
        // One editable mesh/material pack per object. Textures are copied once per level.
        internal static void OwnAssets(GameObject root, bool keepOwnedMeshes=false)
        {
            string levelFolder=OwnedFolder();
            Renderer[] renderers=root.GetComponentsInChildren<Renderer>(true);
            PrepareTextures(renderers,levelFolder);
            // Reuse one owned container directory. A fresh directory per object
            // forces an extra import cycle before the mesh/material file itself.
            string folder=levelFolder+"/Objects";
            if(!AssetDatabase.IsValidFolder(folder)){Directory.CreateDirectory(Paths.Full(folder));AssetDatabase.ImportAsset(folder,ImportAssetOptions.ForceSynchronousImport);}
            var meshes=new Dictionary<Mesh,Mesh>();var materials=new Dictionary<Material,Material>();
            var created=new List<UnityEngine.Object>();
            Func<Mesh,Mesh> copyMesh=delegate(Mesh source) {
                Mesh own;if(meshes.TryGetValue(source,out own))return own;
                if(keepOwnedMeshes && AssetDatabase.GetAssetPath(source).StartsWith(levelFolder+"/",StringComparison.Ordinal))return source;
                own=UnityEngine.Object.Instantiate(source);own.name=source.name;meshes.Add(source,own);created.Add(own);return own;
            };
            foreach(MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))if(filter.sharedMesh!=null)filter.sharedMesh=copyMesh(filter.sharedMesh);
            foreach(MeshCollider collider in root.GetComponentsInChildren<MeshCollider>(true))if(collider.sharedMesh!=null)collider.sharedMesh=copyMesh(collider.sharedMesh);
            foreach(SkinnedMeshRenderer skin in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))if(skin.sharedMesh!=null)skin.sharedMesh=copyMesh(skin.sharedMesh);
            foreach(Renderer renderer in renderers)
            {
                Material[] next=renderer.sharedMaterials;
                for(int i=0;i<next.Length;i++)
                {
                    Material source=next[i];if(source==null)continue;Material own;
                    if(!materials.TryGetValue(source,out own))
                    {
                        own=new Material(source);own.name=source.name;PortableMaterial(own);
                        for(int p=0;own.shader!=null && p<ShaderUtil.GetPropertyCount(own.shader);p++)
                            if(ShaderUtil.GetPropertyType(own.shader,p)==ShaderUtil.ShaderPropertyType.TexEnv)
                            {
                                string property=ShaderUtil.GetPropertyName(own.shader,p);Texture texture=own.GetTexture(property);
                                if(texture!=null)own.SetTexture(property,OwnTexture(texture,levelFolder));
                            }
                        materials.Add(source,own);created.Add(own);
                    }
                    next[i]=own;
                }
                renderer.sharedMaterials=next;
            }
            if(created.Count==0)return;
            string pack=folder+"/"+Guid.NewGuid().ToString("N").Substring(0,12)+".asset";
            // Serialize all subassets together, then import this new file once.
            // This avoids a global SaveAssets and its project-wide save/import callbacks.
            for(int i=0;i<created.Count;i++)created[i].name=(created[i] is Mesh?"mesh_":"material_")+i;
            if(File.Exists(Paths.Full(pack)))throw new IOException("Owned asset pack collision: "+pack);
            UnityEditorInternal.InternalEditorUtility.SaveToSerializedFileAndForget(created.ToArray(),Paths.Full(pack),true);
            AssetDatabase.ImportAsset(pack,ImportAssetOptions.ForceSynchronousImport);
            UnityEngine.Object[] loaded=AssetDatabase.LoadAllAssetsAtPath(pack);
            var imported=new Dictionary<UnityEngine.Object,UnityEngine.Object>();var used=new HashSet<UnityEngine.Object>();
            foreach(UnityEngine.Object original in created)
                foreach(UnityEngine.Object asset in loaded)
                    if(!used.Contains(asset) && asset.GetType()==original.GetType() && asset.name==original.name){imported.Add(original,asset);used.Add(asset);break;}
            // Unity can rename the one main asset to its filename.
            var unmatched=created.FindAll(x=>!imported.ContainsKey(x));var extra=new List<UnityEngine.Object>();foreach(UnityEngine.Object asset in loaded)if(!used.Contains(asset))extra.Add(asset);
            if(unmatched.Count==1 && extra.Count==1 && unmatched[0].GetType()==extra[0].GetType())imported.Add(unmatched[0],extra[0]);
            if(imported.Count!=created.Count)throw new IOException("Editable pack did not retain every mesh/material: "+pack);
            foreach(MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))if(filter.sharedMesh!=null && imported.ContainsKey(filter.sharedMesh))filter.sharedMesh=(Mesh)imported[filter.sharedMesh];
            foreach(MeshCollider collider in root.GetComponentsInChildren<MeshCollider>(true))if(collider.sharedMesh!=null && imported.ContainsKey(collider.sharedMesh))collider.sharedMesh=(Mesh)imported[collider.sharedMesh];
            foreach(SkinnedMeshRenderer skin in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))if(skin.sharedMesh!=null && imported.ContainsKey(skin.sharedMesh))skin.sharedMesh=(Mesh)imported[skin.sharedMesh];
            foreach(Renderer renderer in renderers)
            {
                Material[] slots=renderer.sharedMaterials;for(int i=0;i<slots.Length;i++)if(slots[i]!=null && imported.ContainsKey(slots[i]))slots[i]=(Material)imported[slots[i]];renderer.sharedMaterials=slots;
            }
            foreach(Component component in root.GetComponentsInChildren<Component>(true))if(component!=null && component.GetType().Name=="pb_Object")
            {
                SerializedObject data=new SerializedObject(component);SerializedProperty property=data.GetIterator();bool changed=false;
                while(property.Next(true))if(property.propertyType==SerializedPropertyType.ObjectReference && property.objectReferenceValue!=null)
                {
                    Material material=property.objectReferenceValue as Material,copy;
                    if(material!=null && materials.TryGetValue(material,out copy)){property.objectReferenceValue=imported[copy];changed=true;}
                }
                if(changed)data.ApplyModifiedProperties();
            }
            foreach(UnityEngine.Object original in created)if(original!=null && !EditorUtility.IsPersistent(original))UnityEngine.Object.DestroyImmediate(original);
        }
        internal static Texture OwnTexture(Texture texture,string levelFolder)
        {
            string source=AssetDatabase.GetAssetPath(texture);
            if(!source.StartsWith("Assets/",StringComparison.Ordinal) || source.StartsWith(levelFolder+"/",StringComparison.Ordinal))return texture;
            texture=ResolveTextureSource(texture);source=AssetDatabase.GetAssetPath(texture);
            string key=TextureKey(texture,levelFolder);
            Texture owned;if(ownedTextures.TryGetValue(key,out owned) && owned!=null)return owned;
            bool created;string target=CopyTextureFile(texture,levelFolder,out created);
            if(created)AssetDatabase.ImportAsset(target,ImportAssetOptions.ForceSynchronousImport);
            owned=FindTexture(target,texture);
            if(owned==null){AssetDatabase.ImportAsset(target,ImportAssetOptions.ForceSynchronousImport);owned=FindTexture(target,texture);}
            if(owned==null)throw new IOException("Native texture copy did not retain its name, type and dimensions: "+source);
            Texture2D before=texture as Texture2D,after=owned as Texture2D;
            if(before!=null && (after==null || before.format!=after.format || before.mipmapCount!=after.mipmapCount))throw new IOException("Owned texture changed its native format or mip chain: "+source);
            if(owned.filterMode!=texture.filterMode || owned.wrapMode!=texture.wrapMode || owned.anisoLevel!=texture.anisoLevel)throw new IOException("Owned texture changed sampling settings: "+source);
            ownedTextures[key]=owned;return owned;
        }
        static string TextureKey(Texture texture,string levelFolder)
        {return levelFolder+"|"+AssetDatabase.GetAssetPath(texture)+"|"+texture.name+"|"+texture.GetType().Name+"|"+texture.width+"x"+texture.height;}
        static string CopyTextureFile(Texture texture,string levelFolder,out bool created)
        {
            string source=AssetDatabase.GetAssetPath(texture);created=false;
            // v2 bypasses old serialized clones: Unity can return a texture object
            // after rejecting a non-readable clone, leaving its pixel data invalid.
            string folder=levelFolder+"/Textures/native-v2";
            if(!AssetDatabase.IsValidFolder(folder)){Directory.CreateDirectory(Paths.Full(folder));AssetDatabase.ImportAsset(folder,ImportAssetOptions.ForceSynchronousImport);}
            string target=folder+"/"+AssetDatabase.AssetPathToGUID(source)+Path.GetExtension(source);
            if(!File.Exists(Paths.Full(target)))
            {
                // Preserve the encoded file, all native subassets and importer
                // settings without cloning a GPU-only/non-readable Texture.
                string metadata=Paths.Full(source)+".meta";
                if(!File.Exists(metadata))throw new IOException("Texture importer metadata is missing: "+source);
                string copyMetadata=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(metadata),@"(?m)^guid: [a-fA-F0-9]{32}[ \t]*\r?$","guid: "+Guid.NewGuid().ToString("N"));
                File.Copy(Paths.Full(source),Paths.Full(target),false);
                File.WriteAllText(Paths.Full(target)+".meta",copyMetadata);
                created=true;
            }
            return target;
        }
        internal static Texture ResolveTextureSource(Texture texture)
        {
            for(int depth=0;depth<8;depth++)
            {
                string path=AssetDatabase.GetAssetPath(texture);
                if(!path.StartsWith("Assets/LevelMaker/UserAssets/",StringComparison.Ordinal) || !path.Contains("/Textures/") || path.Contains("/native-v2/"))break;
                string guid=Path.GetFileNameWithoutExtension(path);if(!System.Text.RegularExpressions.Regex.IsMatch(guid,@"^[a-fA-F0-9]{32}$"))break;
                string source=AssetDatabase.GUIDToAssetPath(guid);if(String.IsNullOrEmpty(source) || source==path)break;
                Texture original=FindTexture(source,texture);if(original==null)break;texture=original;
            }
            return texture;
        }
        internal static Texture FindTexture(string path,Texture source)
        {
            Texture unique=null;int count=0;
            foreach(UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                Texture texture=asset as Texture;
                if(texture==null || texture.GetType()!=source.GetType() || texture.width!=source.width || texture.height!=source.height)continue;
                if(texture.name==source.name)return texture;
                unique=texture;count++;
            }
            return count==1?unique:null;
        }
        internal static void PortableMaterial(Material material)
        {
            if (material == null || material.shader == null) return;
            Shader editable = Shader.Find("LevelMaker/Editable/" + material.shader.name);
            if (editable != null) material.shader = editable;
        }
        internal static string Safe(string name)
        { return System.Text.RegularExpressions.Regex.Replace(name, @"[^A-Za-z0-9_-]", "_").Trim('_'); }
    }
    internal sealed class ObjectCatalogInvalidation : AssetPostprocessor
    {
        static bool HasCatalog(string[] paths){foreach(string path in paths)if(path==ObjectLibrary.CatalogPath)return true;return false;}
        static void OnPostprocessAllAssets(string[] imported,string[] deleted,string[] moved,string[] movedFrom)
        {if(HasCatalog(imported) || HasCatalog(deleted) || HasCatalog(moved) || HasCatalog(movedFrom))ObjectLibrary.Invalidate();}
    }
}
