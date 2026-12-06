using UnityEngine;

public class AddMoreLivesController : MonoBehaviour
{
	public GameObject VideoAdsEnabled;

	public GameObject VideoAdsDisabled;

	public GameObject FacebookLivesInfoEnabled;

	private bool _videosEnabled;

	private void Awake()
	{
		_videosEnabled = ServiceLocator.Instance.VideoAdMgr.IsEnabled();
		if (_videosEnabled)
		{
			PrepareVideo();
		}
		Initialize();
	}

	public void Initialize()
	{
		ShowVideoAd(_videosEnabled);
		ShowFacebookGift();
	}

	private void PrepareVideo()
	{
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.UpdateLiveReward();
	}

	private void ShowVideoAd(bool show)
	{
		bool flag = ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardLivesAvaliable(UserState.Instance.Lives);
		bool flag2 = show && flag;
		VideoAdsEnabled.SetActive(flag2);
		VideoAdsDisabled.SetActive(!flag2);
	}

	private void LateUpdate()
	{
		ShowFacebookGift();
	}

	private void ShowFacebookGift()
	{
		FacebookLivesInfoEnabled.SetActive(!UserState.Instance.GivenFacebookGift);
	}
}
