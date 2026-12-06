#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using SocialPoint.Attributes;
using UnityEngine;
using UnityEngine.SceneManagement;

// Campaign transport only: the recovered GameController/GameMode/HUD own gameplay.
public class DL_LevelMakerCampaignSession : MonoBehaviour
{
    static DL_LevelMakerCampaignSession instance;
    bool loading;
    public static bool HasCampaignContext(string sceneName)
    {
        TextAsset profile=Resources.Load("LevelMakerGameplay") as TextAsset;
        if(profile==null) throw new InvalidOperationException("Verified local gameplay profile is missing.");
        AttrDic campaigns=new JsonAttrParser().ParseString(profile.text).AsDic["episodes_levels"].AsDic;
        foreach(var campaign in campaigns)
            foreach(Attr row in campaign.Value.AsList)
                if(row.AsDic["scene_name"].AsValue.ToString()==sceneName) return true;
        return false;
    }
    public static LevelData PrepareContext()
    {
        if(!DL_LevelMakerNativeSession.CampaignActive) throw new InvalidOperationException("No native campaign session.");
        LevelData level=GameData.Instance.FindLevelAndSetGameMode(DL_LevelMakerNativeSession.ContextSceneName);
        if(level==null) throw new InvalidOperationException("No genuine campaign record for "+DL_LevelMakerNativeSession.ContextSceneName);
        UserState.Instance.PrepareLocalCampaignLevel(level);
        Debug.Log("[Level Maker] Genuine campaign context: "+level.CampaignId+" / "+level.Id+" / "+level.SceneName+" / "+level.LevelGameType);
        return level;
    }
    void Awake() { instance=this; }
    void OnDestroy() { if(instance==this) instance=null; }
    public IEnumerator LoadSelectedLevel()
    {
        if(loading) yield break;
        loading=true;
        string path=DL_LevelMakerNativeSession.ScenePath;
        string entry=Path.GetFileNameWithoutExtension(path);
        // The staged campaign has its authored gameplay containers awake. Context exists before Awake.
        AsyncOperation operation=SceneManager.LoadSceneAsync(entry,LoadSceneMode.Single);
        if(operation==null) throw new InvalidOperationException("Could not load native campaign staging scene: "+path);
        yield return operation;
        Scene scene=SceneManager.GetSceneByName(entry);
        if(!scene.IsValid() || !scene.isLoaded) throw new InvalidOperationException("Native campaign scene did not finish loading: "+path);
        SceneManager.SetActiveScene(scene);
        loading=false;
        Debug.Log("[Level Maker] Native campaign loaded: "+path+". Original controller, goals, camera, HUD and mechanics own initialization.");
    }
    public static void Replay()
    {
        if(instance==null || !DL_LevelMakerNativeSession.CampaignActive) throw new InvalidOperationException("No campaign test to replay.");
        if(instance.loading) return;
        instance.StartCoroutine(instance.ReplaySelected());
    }
    IEnumerator ReplaySelected()
    {
        Time.timeScale=1f;
        PrepareContext(); // Completion may advance campaign state; always replay the selected native scene.
        ServiceLocator.Instance.InGameGUIControllersSpawner.ResetLocalCampaignUI();
        yield return null;
        yield return StartCoroutine(LoadSelectedLevel());
    }
    void OnGUI()
    {
        if(!DL_LevelMakerNativeSession.CampaignActive) return;
        if(GUI.Button(new Rect(Screen.width-150,5,145,25),"Back to editing")) DL_LevelMakerNativeSession.ReturnToEditing();
        if(!loading && (SceneManager.GetActiveScene().name=="EndLevelScene" || UnityEngine.Object.FindObjectOfType<GUILevelFailController>()!=null))
            if(GUI.Button(new Rect(Screen.width-150,35,145,25),"Replay level")) Replay();
    }
}
#endif
