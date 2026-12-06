using UnityEngine;

internal class FacebookInviteHelper
{
	public delegate void ResultDelegate(bool success, int amount = 0);

	private static FacebookInviteHelper _instance;

	private string _source;

	private ResultDelegate _resultDelegate;

	private Vector3 _particlePosition;

	public static FacebookInviteHelper Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new FacebookInviteHelper();
			}
			return _instance;
		}
	}

	public void Invite(string source, ResultDelegate resultDelegate, Vector3 particlePosition)
	{
		_source = source;
		_resultDelegate = resultDelegate;
		_particlePosition = particlePosition;
		if (HttpConnectionManager.Instance.FacebookInvite(OnSuccess, OnFail))
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		else
		{
			resultDelegate(false);
		}
	}

	private void OnSuccess()
	{
		int amountInvitesDone = GameData.Instance.AmountInvitesDone;
		if (amountInvitesDone > 0)
		{
			EventTrackerHelper.FacebookInvite(amountInvitesDone, _source);
		}
		UserState instance = UserState.Instance;
		if (instance.ViralGachaAvailableTimeLeft <= 0f)
		{
			int asInt = GameData.Instance.GetViralityGlobalByKey("number_of_friend_to_invite_to_gift", "1").AsInt;
			instance.ViralGachaAvailable = amountInvitesDone >= asInt;
			instance.SaveState(true);
		}
		Dismiss("tid_facebook_popup_send_invitation");
		_resultDelegate(true, amountInvitesDone);
	}

	private void OnFail()
	{
		Dismiss("tid_facebook_popup_cancel_invitation");
		_resultDelegate(false);
	}

	private void Dismiss(string text)
	{
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("PanelParticleText"), _particlePosition, Quaternion.identity);
		gameObject.transform.GetChild(0).GetComponentInChildren<UILabel>().SetKey(text);
		UIController.Instance.HideTopBlockScreen();
	}
}
