using System.Collections.Generic;
using UnityEngine;

public class DebugVideoAdsPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugVideoAdsPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Request Video Ad", Color.white, RequestVideoAd));
		_buttons.Add(new DebugButtonInfo("Show Video Ad", Color.white, ShowVideoAd));
		_buttons.Add(new DebugButtonInfo("Reset Video Ad Lives", Color.white, ResetVideoAdLives));
		_buttons.Add(new DebugButtonInfo("Reset Video Ad Resources", Color.white, ResetVideoAdResources));
		_buttons.Add(new DebugButtonInfo("Reset Video Ad All", Color.white, ResetVideoAd));
	}

	public override void Start()
	{
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		string text = "Current Daily Count : " + UserState.Instance.GetVideoAdsUserState().DailyCountRewardLive;
		string text2 = "Config Max Daily Count : " + GameData.Instance.GetVideoAdsData().DailyMaxLive;
		string text3 = "Current Last Video TS : " + UserState.Instance.GetVideoAdsUserState().LastVideoTSRewardLive;
		string text4 = "Config Cooldown : " + GameData.Instance.GetVideoAdsData().CooldownLive;
		string text5 = "Video For Reward Life Available : " + ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardLivesAvaliable(UserState.Instance.Lives);
		string text6 = "Video For Reward Resource Index : " + UserState.Instance.GetVideoAdsUserState().IndexRewardResource;
		string text7 = "Video For Reward Resource Count : " + GameData.Instance.GetVideoAdsData().RewardResources.Count;
		string text8 = "Video For Reward Resource TS : " + UserState.Instance.GetVideoAdsUserState().FirstVideoTSRewardResource;
		string text9 = "Video For Reward Resource Available : " + ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text2);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text3);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text4);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text5);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text6);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text7);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text8);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text9);
		GUILayout.EndHorizontal();
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}

	private static void RequestVideoAd(DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
	}

	private static void ShowVideoAd(DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoLive("LivesPlus");
	}

	private static void ResetVideoAdLives(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.GetVideoAdsUserState().ResetLive();
		UserState.Instance.AdminSave();
	}

	private static void ResetVideoAdResources(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.GetVideoAdsUserState().ResetResource();
		UserState.Instance.AdminSave();
	}

	private static void ResetVideoAd(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.GetVideoAdsUserState().Reset();
		UserState.Instance.AdminSave();
	}
}
