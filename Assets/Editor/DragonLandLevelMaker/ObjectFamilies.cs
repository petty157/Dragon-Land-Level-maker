using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace DragonLand.LevelMaker
{
    internal sealed class ObjectFamily
    {
        internal string label,category,searchText;internal string[] presetLabels;
        internal readonly List<ObjectEntry> entries=new List<ObjectEntry>();
        internal readonly List<List<ObjectAppearance>> choices=new List<List<ObjectAppearance>>();
    }
    internal static class ObjectFamilies
    {
        [Serializable] sealed class Index {public Row[] entries;}
        [Serializable] sealed class Row {public string id,category;}
        static Dictionary<string,string> categories;
        static ObjectCatalog builtCatalog;
        static List<ObjectFamily> builtFamilies;
        static DateTime categoryStamp;
        static string Category(ObjectEntry entry)
        {
            if(categories==null)
            {
                categories=new Dictionary<string,string>();string path=Paths.Full("Assets/LevelMaker/Configuration/object-browser-index.json");
                if(File.Exists(path))foreach(Row row in JsonUtility.FromJson<Index>(File.ReadAllText(path)).entries)categories[row.id]=row.category;
            }
            if(entry.id.StartsWith("native_boss_ep",StringComparison.Ordinal))return "Bosses";
            if(entry.label.Replace(" ","").Replace("_","").IndexOf("plaguecopy",StringComparison.OrdinalIgnoreCase)>=0)return "Enemies";
            string value;if(categories.TryGetValue(entry.id,out value))return value;
            return entry.category=="Ground and platforms"?"Platforms":entry.category=="Decorations"?"Props":entry.category=="Mechanisms"?"Moving objects":entry.category=="Environment"?"Water and sky":entry.category;
        }
        internal static bool ReplacedBoss(ObjectEntry entry,ObjectCatalog catalog)
        {return !entry.id.StartsWith("native_boss_ep",StringComparison.Ordinal) && Category(entry)=="Bosses" && entry.appearances.Exists(a=>catalog.objects.Exists(primary=>primary.id=="native_boss_ep"+a.episode));}
        internal static List<ObjectFamily> Build(ObjectCatalog catalog)
        {
            string index=Paths.Full("Assets/LevelMaker/Configuration/object-browser-index.json");DateTime stamp=File.GetLastWriteTimeUtc(index);
            if(stamp!=categoryStamp){categories=null;builtCatalog=null;categoryStamp=stamp;}
            if(catalog!=null && catalog==builtCatalog)return builtFamilies;
            var groups=new Dictionary<string,ObjectFamily>(StringComparer.OrdinalIgnoreCase);var result=new List<ObjectFamily>();if(catalog==null)return result;
            foreach(ObjectEntry entry in catalog.objects)
            {
                if(ReplacedBoss(entry,catalog))continue;
                if(!String.IsNullOrEmpty(entry.aliasOf))continue;List<ObjectAppearance> choices=ObjectLibrary.UsableAppearances(entry);if(choices.Count==0)continue;
                choices.Sort(delegate(ObjectAppearance a,ObjectAppearance b){return a.episode.CompareTo(b.episode);});
                string category=Category(entry),key=category+"|"+entry.label.Trim();ObjectFamily family;
                if(!groups.TryGetValue(key,out family)){family=new ObjectFamily{label=entry.label,category=category,searchText=entry.label.Replace('_',' ')+" "+category};groups.Add(key,family);result.Add(family);}
                family.entries.Add(entry);family.choices.Add(choices);
                foreach(ObjectAppearance choice in choices)family.searchText+=" "+(choice.sourceBundle??"").Replace('_',' ')+" Episode "+choice.episode;
            }
            foreach(ObjectFamily family in result)
            {
                if(family.category=="Bosses" && !family.entries.Exists(e=>e.id.StartsWith("native_boss_ep",StringComparison.Ordinal)))
                {
                    string name=family.label.ToLowerInvariant();
                    family.label=name.Contains("penguin")?"Penguin boss":name.Contains("plague")?"Plague clone":name.Contains("ep1")?"Walker boss (Episode 1)":name.Contains("spiky")?"Spiky boss":family.label;
                    family.searchText+=" "+family.label;
                }
                family.presetLabels=new string[family.entries.Count];var used=new Dictionary<string,int>();
                for(int i=0;i<family.entries.Count;i++)
                {
                    ObjectAppearance first=family.choices[i][0];string label=Path.GetFileNameWithoutExtension(first.sourceBundle??"Native preset").Replace('_',' ');int count;used.TryGetValue(label,out count);used[label]=++count;
                    family.presetLabels[i]=label+(count==1?"":" / "+count);
                }
            }
            result.Sort(delegate(ObjectFamily a,ObjectFamily b){return String.Compare(a.label,b.label,StringComparison.OrdinalIgnoreCase);});builtCatalog=catalog;builtFamilies=result;return result;
        }
    }
}
