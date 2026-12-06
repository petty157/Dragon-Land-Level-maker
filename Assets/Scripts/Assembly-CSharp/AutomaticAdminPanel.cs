using UnityEngine;

public class AutomaticAdminPanel : MonoBehaviour
{
	public AdminPanel adminPanel;

	private DebugCheatPanel _cheatPanel;

	private DebugResourcesPanel _resourcesPanel;

	private DebugGiveCrystalsPanel _giveCrystalsPanel;

	public void Start()
	{
		_cheatPanel = new DebugCheatPanel();
		_resourcesPanel = new DebugResourcesPanel();
		_giveCrystalsPanel = new DebugGiveCrystalsPanel();
	}

	public void PassLevel()
	{
		Debug.Log("pressed button1 - PassLevel");
		_cheatPanel.PassLevelMethod();
	}

	public void PassLevelToGUI()
	{
		Debug.Log("pressed button2 - PassLevelToGUI");
		_cheatPanel.PassLevelByGUIMethod();
	}

	public void FillLives()
	{
		Debug.Log("pressed button3 - FillLives");
		_resourcesPanel.FillLivesMethod();
	}

	public void FillCoins()
	{
		Debug.Log("pressed button4 - FillCoins");
		_resourcesPanel.FillCoinsMethod();
	}

	public void ResetUser()
	{
		Debug.Log("pressed button5 - ResetUser");
		UserState.ResetUserState();
		UserState.Instance.SaveState(true);
		ServiceLocator.Instance.RestartApp();
	}

	public void GiveEpisode1Crystals()
	{
		Debug.Log("pressed button6 - GiveEpisode1Crystals");
		_giveCrystalsPanel.GiveCrystalsForEpisode1();
	}

	public void OpenAdminPanel()
	{
		base.gameObject.SetActive(true);
	}

	public void CloseAdminPanel()
	{
		base.gameObject.SetActive(false);
	}
}
