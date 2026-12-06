using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    public static class SubstanceTextureSnapshot
    {
        [Serializable] public class Evidence { public string assetPath,guid; public int width,height,mips,nonzeroPixels; public string[] mipSha256; }
        static Color32[] Read(Texture source,Material reader,int mip,int width,int height,bool encodeGamma)
        {
            RenderTexture previous=RenderTexture.active;bool previousWrite=GL.sRGBWrite;
            RenderTexture target=RenderTexture.GetTemporary(width,height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear);
            Texture2D copy=new Texture2D(width,height,TextureFormat.ARGB32,false,true);
            try
            {
                reader.SetFloat("_SourceMip",mip);reader.SetFloat("_EncodeGamma",encodeGamma ? 1 : 0);GL.sRGBWrite=false;
                RenderTexture.active=target;GL.Clear(true,true,Color.black);
                Graphics.Blit(source,target,reader);RenderTexture.active=target;
                copy.ReadPixels(new Rect(0,0,width,height),0,0,false);copy.Apply(false,false);return copy.GetPixels32();
            }
            finally { RenderTexture.active=previous;GL.sRGBWrite=previousWrite;RenderTexture.ReleaseTemporary(target);UnityEngine.Object.DestroyImmediate(copy); }
        }
        public static Evidence Capture(Texture source,int originalColorSpace,string path)
        {
            if(!path.StartsWith("Assets/LevelMaker/ConvertedAssets/SubstanceSnapshots_20261012/",StringComparison.Ordinal)) throw new IOException("Snapshot must use an owned native asset path");
            bool existing=File.Exists(Paths.Full(path));
            Shader shader=Shader.Find("Hidden/DragonLandLevelMaker/SubstanceMipRead");
            if(shader==null || !shader.isSupported) throw new IOException("Exact mip transfer shader is unavailable");
            Material reader=new Material(shader);Texture2D snapshot=null;
            try
            {
                reader.SetFloat("_QueryLevels",1);Color32[] query=Read(source,reader,0,1,1,false);int mips=query[0].r;
                if(mips<1 || mips>16) throw new IOException("GPU did not expose a valid source mip count: "+mips);
                reader.SetFloat("_QueryLevels",0);
                bool srgb=originalColorSpace==1;
                snapshot=existing ? AssetDatabase.LoadAssetAtPath<Texture2D>(path) : new Texture2D(source.width,source.height,TextureFormat.RGBA32,mips>1,!srgb);
                if(snapshot==null || snapshot.width!=source.width || snapshot.height!=source.height)throw new IOException("Existing recovery snapshot size differs");
                if(snapshot.mipmapCount!=mips) throw new IOException("Native snapshot mip count differs from source");
                if(existing)
                {
                    if(snapshot.name!=source.name || snapshot.filterMode!=source.filterMode || snapshot.wrapMode!=source.wrapMode || snapshot.anisoLevel!=source.anisoLevel || snapshot.mipMapBias!=source.mipMapBias)throw new IOException("Existing recovery snapshot settings differ");
                }
                else {snapshot.name=source.name;snapshot.filterMode=source.filterMode;snapshot.wrapMode=source.wrapMode;snapshot.anisoLevel=source.anisoLevel;snapshot.mipMapBias=source.mipMapBias;}
                List<string> hashes=new List<string>();int nonzero=0;
                for(int mip=0;mip<mips;mip++)
                {
                    Color32[] pixels=Read(source,reader,mip,Math.Max(1,source.width>>mip),Math.Max(1,source.height>>mip),srgb && QualitySettings.activeColorSpace==ColorSpace.Linear);
                    byte[] raw=new byte[pixels.Length*4];
                    for(int i=0;i<pixels.Length;i++)
                    {
                        raw[4*i]=pixels[i].r;raw[4*i+1]=pixels[i].g;raw[4*i+2]=pixels[i].b;raw[4*i+3]=pixels[i].a;
                        if(mip==0 && (pixels[i].r!=0 || pixels[i].g!=0 || pixels[i].b!=0 || pixels[i].a!=0))nonzero++;
                    }
                    using(System.Security.Cryptography.SHA256 hash=System.Security.Cryptography.SHA256.Create()) hashes.Add(BitConverter.ToString(hash.ComputeHash(raw)).Replace("-","").ToLowerInvariant());
                    if(existing)
                    {
                        Color32[] old=snapshot.GetPixels32(mip);
                        for(int i=0;i<old.Length;i++)if(!old[i].Equals(pixels[i]))throw new IOException("Existing recovery snapshot pixels differ; overwrite refused");
                    }
                    else snapshot.SetPixels32(pixels,mip);
                }
                if(!existing)snapshot.Apply(false,false);
                // Compare the native snapshot against the original GPU sampling
                // at every mip before writing it as an authoring asset.
                for(int mip=0;mip<mips;mip++)
                {
                    Color32[] actual=Read(snapshot,reader,mip,Math.Max(1,source.width>>mip),Math.Max(1,source.height>>mip),srgb && QualitySettings.activeColorSpace==ColorSpace.Linear);
                    Color32[] expected=snapshot.GetPixels32(mip);
                    for(int i=0;i<actual.Length;i++)if(!actual[i].Equals(expected[i])) throw new IOException("Snapshot GPU sample differs from captured mip pixels");
                }
                if(!existing) {Directory.CreateDirectory(Path.GetDirectoryName(Paths.Full(path)));AssetDatabase.CreateAsset(snapshot,path);} snapshot=null;
                return new Evidence { assetPath=path,guid=AssetDatabase.AssetPathToGUID(path),width=source.width,height=source.height,mips=mips,nonzeroPixels=nonzero,mipSha256=hashes.ToArray() };
            }
            finally { UnityEngine.Object.DestroyImmediate(reader);if(snapshot!=null && !existing) UnityEngine.Object.DestroyImmediate(snapshot); }
        }
    }
}
