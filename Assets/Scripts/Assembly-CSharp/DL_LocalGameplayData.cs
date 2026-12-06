#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using SocialPoint.Attributes;

// Private-only provider. Neither the original database nor a server is read at Play startup.
public static class DL_LocalGameplayData
{
    static string Key { get { return "DL_LocalGameplayData:"+Application.dataPath+":"; } }
    public static bool Enabled { get { return EditorPrefs.GetBool(Key+"enabled",true); } set { EditorPrefs.SetBool(Key+"enabled",value); } }
    public static bool Active { get { return Enabled && DL_LevelMakerNativeSession.Active; } }
    public static AttrDic Read()
    {
        long started=DL_PrivateRuntimeAudit.Tick();
        TextAsset profile=Resources.Load("LevelMakerGameplay") as TextAsset;
        if(profile==null) throw new InvalidOperationException("Verified local gameplay profile is missing; full GameData fallback is not permitted for this mode.");
        AttrDic data=new JsonAttrParser().ParseString(profile.text).AsDic;
        DL_PrivateRuntimeAudit.DataRead("LevelMakerGameplay",profile.text,started);
        if (DL_LevelMakerNativeSession.CampaignActive)
        {
            started=DL_PrivateRuntimeAudit.Tick();
            TextAsset campaign=Resources.Load("LevelMakerCampaign") as TextAsset;
            if(campaign==null) throw new InvalidOperationException("Verified campaign gameplay tables are missing; full GameData fallback is not permitted.");
            AttrDic extra=new JsonAttrParser().ParseString(campaign.text).AsDic;
            foreach(var table in extra) data.Set(table.Key,table.Value);
            DL_PrivateRuntimeAudit.DataRead("LevelMakerCampaign",campaign.text,started);
        }
        return data;
    }
}
#endif
