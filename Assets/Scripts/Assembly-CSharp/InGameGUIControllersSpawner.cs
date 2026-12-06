using UnityEngine;

public class InGameGUIControllersSpawner : MonoBehaviour
{
#if UNITY_EDITOR
    public void ResetLocalCampaignUI()
    {
        if(!DL_LevelMakerNativeSession.CampaignActive) throw new System.InvalidOperationException("Private campaign session required.");
        if(guiScene!=null) Object.Destroy(guiScene.gameObject);
        if(joystickScene!=null) Object.Destroy(joystickScene);
        guiScene=null; joystickScene=null; levelFailed=null; dialogBoss=null;
    }
#endif
	private GameObject guiScenePrefab;

	private GameObject guiMultiplayerScenePrefab;

	private GameObject joystickScenePrefab;

	private GameObject levelFailedPrefab;

	private GameObject dialogBossPrefab;

	private GameObject rewardRoomPrefab;

	private GUIGameSceneController guiScene;

	private GUIMultiplayerSceneController guiMultiplayerScene;

	private GameObject joystickScene;

	private GUILevelFailController levelFailed;

	private GUIDialogBoss dialogBoss;

	private GUIMainRewardRoom rewardRoom;

	private void OnDestroy()
	{
		guiScenePrefab = null;
		guiMultiplayerScenePrefab = null;
		joystickScenePrefab = null;
		levelFailedPrefab = null;
		dialogBossPrefab = null;
		rewardRoomPrefab = null;
		if (guiScene != null)
		{
			Object.Destroy(guiScene);
			guiScene = null;
		}
		if (guiMultiplayerScene != null)
		{
			Object.Destroy(guiMultiplayerScene);
			guiMultiplayerScene = null;
		}
		if (joystickScene != null)
		{
			Object.Destroy(joystickScene);
			joystickScene = null;
		}
		if (levelFailed != null)
		{
			Object.Destroy(levelFailed);
			levelFailed = null;
		}
		if (dialogBoss != null)
		{
			Object.Destroy(dialogBoss);
			dialogBoss = null;
		}
		if (rewardRoom != null)
		{
			Object.Destroy(rewardRoom);
			rewardRoom = null;
		}
	}

	public GUIGameSceneController SpawnGUIPrefab()
	{
		if (guiScene == null)
		{
			guiScenePrefab = Resources.Load("GUIGame") as GameObject;
			guiScene = Object.Instantiate(guiScenePrefab).GetComponent<GUIGameSceneController>();
			guiScene.transform.SetParent(base.transform);
		}
		else
		{
			guiScene.ResetPanels();
			guiScene.ResetGUI();
			guiScene.gameObject.SetActive(true);
		}
		return guiScene;
	}

	public GUIMultiplayerSceneController SpawnGUIMultiplayerPrefab()
	{
		if (guiMultiplayerScenePrefab == null)
		{
			guiMultiplayerScenePrefab = Resources.Load("GUIMultiplayer") as GameObject;
		}
		guiMultiplayerScene = Object.Instantiate(guiMultiplayerScenePrefab).GetComponent<GUIMultiplayerSceneController>();
		guiMultiplayerScene.transform.SetParent(base.transform);
		return guiMultiplayerScene;
	}

	public JoystickController SpawnJoystickPrefab()
	{
		if (joystickScene == null)
		{
			joystickScenePrefab = Resources.Load("JoystickGame") as GameObject;
			joystickScene = Object.Instantiate(joystickScenePrefab);
			joystickScene.transform.SetParent(base.transform);
		}
		joystickScene.gameObject.SetActive(true);
		return joystickScene.GetComponentInChildren<JoystickController>();
	}

	public GUILevelFailController SpawnFailScreenPrefab()
	{
		if (levelFailed == null)
		{
			levelFailedPrefab = Resources.Load("GUILevelLoose") as GameObject;
			levelFailed = Object.Instantiate(levelFailedPrefab).GetComponent<GUILevelFailController>();
			levelFailed.transform.SetParent(guiScene.UIRoot);
			levelFailed.transform.position = Vector3.zero;
			levelFailed.transform.localPosition = Vector3.zero;
			levelFailed.transform.localScale = Vector3.one;
			levelFailed.gameObject.SetActive(true);
		}
		return levelFailed;
	}

	public GUIDialogBoss SpawnDialogBossPrefab()
	{
		if (dialogBoss == null)
		{
			dialogBossPrefab = Resources.Load("GUIDialogBoss") as GameObject;
			dialogBoss = Object.Instantiate(dialogBossPrefab).GetComponent<GUIDialogBoss>();
			dialogBoss.transform.SetParent(guiScene.UIRoot);
			dialogBoss.transform.position = Vector3.zero;
			dialogBoss.transform.localPosition = Vector3.zero;
			dialogBoss.transform.localScale = Vector3.one;
			dialogBoss.gameObject.SetActive(true);
		}
		return dialogBoss;
	}

	public GUIMainRewardRoom SpawnRewardRoomPrefab()
	{
		if (rewardRoom == null)
		{
			rewardRoomPrefab = Resources.Load("GUISceneRoomReward") as GameObject;
			rewardRoom = Object.Instantiate(rewardRoomPrefab).GetComponent<GUIMainRewardRoom>();
			rewardRoom.transform.SetParent(guiScene.UIRoot);
			rewardRoom.transform.position = Vector3.zero;
			rewardRoom.transform.localPosition = Vector3.zero;
			rewardRoom.transform.localScale = Vector3.one;
			rewardRoom.gameObject.SetActive(true);
		}
		return rewardRoom;
	}

	public void ReleaseObjects()
	{
		ReleaseGUIScene();
		ReleaseGUIMultiplayerScene();
		ReleaseJoystickScene();
	}

	private void ReleaseGUIScene()
	{
		if (guiScene != null)
		{
			guiScene.gameObject.SetActive(false);
		}
	}

	private void ReleaseGUIMultiplayerScene()
	{
		if (guiMultiplayerScene != null)
		{
			guiMultiplayerScene.gameObject.SetActive(false);
			guiMultiplayerScene.transform.SetParent(null);
			Object.Destroy(guiMultiplayerScene);
			guiMultiplayerScene = null;
		}
	}

	private void ReleaseJoystickScene()
	{
		if (joystickScene != null)
		{
			joystickScene.gameObject.SetActive(false);
		}
	}

	public void ReleaseFailScreen()
	{
		if (levelFailed != null)
		{
			levelFailed.gameObject.SetActive(false);
			levelFailed.transform.SetParent(null);
			Object.Destroy(levelFailed);
			levelFailed = null;
		}
	}

	public void ReleaseDialogBoss()
	{
		dialogBoss.gameObject.SetActive(false);
		dialogBoss.transform.SetParent(null);
		Object.Destroy(dialogBoss);
		dialogBoss = null;
	}

	public void ReleaseRewardRoom()
	{
		rewardRoom.gameObject.SetActive(false);
		rewardRoom.transform.SetParent(null);
		Object.Destroy(rewardRoom);
		rewardRoom = null;
	}
}
