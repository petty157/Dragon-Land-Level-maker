using System;
using System.Collections;
using UnityEngine;

public class GUIScreenShot : MonoBehaviour
{
	public GameObject campaignShare;

	public GameObject fastTrackNormalShare;

	public UITexture baseTexture;

	public ParticleSystem confettis1;

	public ParticleSystem confettis2;

	public UILabel completedLabel;

	public UILabel fastTrackScore;

	public UILabel fastTrackBestScore;

	private Texture2D shareTexture;

	private GameObject _parentObject;

	private Action AfterShareAction;

	private Action AfterFailShareAction;

	public void SetActionAfterShare(Action act)
	{
		AfterShareAction = act;
	}

	public void SetActionAfterFailShare(Action act)
	{
		AfterFailShareAction = act;
	}

	public void ComposeAndSaveScreenShot(GameObject parentObj, Camera screenShotCamera, int episode, int level)
	{
		confettis1.Play();
		confettis2.Play();
		_parentObject = parentObj;
		campaignShare.SetActive(true);
		fastTrackNormalShare.SetActive(false);
		LevelData anyLevelById = GameData.Instance.GetAnyLevelById(UserState.Instance.CurrentLevel);
		string empty = string.Empty;
		if (anyLevelById != null && !anyLevelById.IsNormalNode)
		{
			completedLabel.SetKey("tid_share_sshot_bonus");
			empty = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_share_text_bonus"), GlobalAppData.HTTPVersionURL);
		}
		else
		{
			completedLabel.SetKey("tid_share_sshot_campaign", false, episode.ToString(), level.ToString());
			empty = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_share_text_campaign"), GlobalAppData.HTTPVersionURL, episode.ToString(), level.ToString());
		}
		if (ScreenShotController.IsValid)
		{
			baseTexture.mainTexture = ScreenShotController.Instance.GetFirstTexture();
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_screen_share_subject");
		StartCoroutine(SaveFinalScreenShot(screenShotCamera, empty, word));
	}

	public void ComposeAndSaveFastTrack(GameObject parentObj, Camera screenShotCamera, int score, int maxScore, bool isMax)
	{
		confettis1.Play();
		confettis2.Play();
		_parentObject = parentObj;
		campaignShare.SetActive(false);
		fastTrackNormalShare.SetActive(true);
		fastTrackScore.SetText(score.ToString());
		fastTrackBestScore.SetText(maxScore.ToString());
		if (ScreenShotController.IsValid)
		{
			baseTexture.mainTexture = ScreenShotController.Instance.GetFirstTexture();
		}
		string empty = string.Empty;
		empty = ((!isMax) ? string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_share_text_fastTrack_normal"), GlobalAppData.HTTPVersionURL, score.ToString(), maxScore.ToString()) : string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_share_text_fastTrack_high_score"), GlobalAppData.HTTPVersionURL, maxScore.ToString()));
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_screen_share_subject");
		StartCoroutine(SaveFinalScreenShot(screenShotCamera, empty, word));
	}

	private IEnumerator SaveFinalScreenShot(Camera screenShotCamera, string localizedText, string localizedSubject)
	{
		UIController.Instance.ShowBlockScreen(false);
		yield return 0;
		yield return new WaitForEndOfFrame();
		if (!shareTexture)
		{
			shareTexture = PrototypeHelper.GetScreenShotTexture(screenShotCamera, true, false, false);
		}
		confettis1.Stop();
		confettis2.Stop();
		if (ScreenShotController.IsValid)
		{
			ScreenShotController.Instance.ShareScreenShot(_parentObject.transform, shareTexture, localizedText, localizedSubject, AfterShareAction, AfterFailShareAction);
		}
	}

	private void UnloadScreenShot()
	{
		if (shareTexture != null)
		{
			Resources.UnloadAsset(shareTexture);
			UnityEngine.Object.Destroy(shareTexture);
			shareTexture = null;
		}
	}

	private void OnDestroy()
	{
		UnloadScreenShot();
	}
}
