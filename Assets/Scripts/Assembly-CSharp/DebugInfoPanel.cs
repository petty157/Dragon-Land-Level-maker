using UnityEngine;

public class DebugInfoPanel : IDebugPanel
{
	public DebugInfoPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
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
		string text = "UserId : " + HttpConnectionManager.Instance.UserId;
		string text2 = "Device Id : " + GlobalAppData.DeviceUid;
		string text3 = "Device String : " + GlobalAppData.DeviceInfo.String;
		string text4 = "UserName : " + UserState.Instance.UserName;
		string text5 = "Build : " + GlobalAppData.Version;
		string text6 = "Version : " + GlobalAppData.ShortVersion;
		string text7 = "Environment : " + HttpConnectionManager.Instance.GetEnvironment();
		string text8 = "Facebook User : " + HttpConnectionManager.Instance.FacebookUser();
		string text9 = "Facebook Link : " + HttpConnectionManager.Instance.FacebookLinkUser();
		string text10 = "GameCenter User : " + HttpConnectionManager.Instance.GameCenterUser();
		string text11 = "GameCenter User Link : " + HttpConnectionManager.Instance.GameCenterLinkUser();
		string text12 = "GooglePlay User : " + HttpConnectionManager.Instance.GooglePlayUser();
		string text13 = "GooglePlay User Link : " + HttpConnectionManager.Instance.GooglePlayLinkUser();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text6);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text5);
		GUILayout.EndHorizontal();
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
		GUILayout.Label(text8);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text9);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text10);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text11);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text12);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text13);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text7);
		GUILayout.EndHorizontal();
	}
}
