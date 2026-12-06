using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

public class BasicPackLogicGO : MonoBehaviour
{
	private void Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		StartCoroutine(BasicPackLogic());
	}

	private IEnumerator BasicPackLogic()
	{
		Caching.CleanCache();
		PlayerPrefs.SetInt("SaveUserStateForItems", 0);
		ServiceLocator.Instance.AllowSync(true);
		UserState.ResetUserState();
		UserState.Instance.SaveState(true);
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(1f));
		ServiceLocator.Instance.RestartApp();
		while (!HttpConnectionManager.Instance.IsLoggedIn)
		{
			yield return null;
		}
		UserState.Instance.ForceCompleteLevel(GAMEMODE.EPISODE, "episode_1", 10, true);
		UserState.Instance.AdminGiveCoins();
		UserState.Instance.AdminGiveGems();
		UserState.Instance.AdminUnlockGameModes();
		UserState.Instance.AminUnlockEpisodes();
		TutorialManager.Instance.FinishTutorial();
		UserState.Instance.EndTutorial(0);
		UserState.Instance.EndTutorial(1);
		UserState.Instance.EndTutorial(2);
		UserState.Instance.EndTutorial(3);
		UserState.Instance.EndTutorial(4);
		UserState.Instance.EndTutorial(5);
		UserState.Instance.EndTutorial(6);
		UserState.Instance.EndTutorial(7);
		UserState.Instance.EndTutorial(9);
		UserState.Instance.EndTutorial(10);
		UserState.Instance.EndTutorial(11);
		UserState.Instance.EndTutorial(12);
		UserState.Instance.EndTutorial(13);
		UserState.Instance.AdminUnlockAllDragons();
		UserState.Instance.AdminBuyAllDragons();
		TutorialManager.SkipAllTutorials = true;
		UserState.Instance.SaveState(true);
		if ((bool)UIController.Instance)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		Object.Destroy(base.gameObject);
	}
}
