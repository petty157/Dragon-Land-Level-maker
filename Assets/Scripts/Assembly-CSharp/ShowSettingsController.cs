using System;
using UnityEngine;

public class ShowSettingsController : MonoBehaviour
{
	public GameObject background;

	public TweenPosition animationMoveUI;

	public TweenPosition animationMoveNodeMap;

	public GameObject containerNoConnectedToFacebook;

	public GameObject containerConnectedToFacebook;

	public GameObject facebookButtonsContainer;

	public Camera cameraToDisplace;

	public bool isActive;

	private string _fbInviteSource;

	public Action ToggleAction;

	private Action SuccessCallback;

	private void Start()
	{
		connectedToFacebook(HttpConnectionManager.Instance.FacebookIsConnected());
		checkFacebookConexion();
		InvokeRepeating("checkFacebookConexion", 1f, 1f);
		facebookButtonsContainer.SetActive(ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled);
	}

	public void CheckIfToggle()
	{
		if (isActive)
		{
			UIController.Instance.LockCamera(false);
		}
	}

	public void Toogle(bool forceDeactivate = false, Action callback = null)
	{
		UIController.Instance.LockBackButton();
		ToggleAction = callback;
		animationMoveNodeMap.SetOnFinished(AnimationDelegate);
		if (forceDeactivate)
		{
			if (!isActive)
			{
				UIController.Instance.UnLockBackButton();
				return;
			}
			isActive = false;
		}
		else
		{
			isActive = !isActive;
		}
		if (isActive)
		{
			UIController.Instance.LockCamera(false);
			NodemapScenesController.Instance.commonElementsObj.EnableDragonSettings();
		}
		else
		{
			UIController.Instance.UnlockCamera(false);
			ToggleAction = (Action)Delegate.Combine(ToggleAction, new Action(NodemapScenesController.Instance.commonElementsObj.DisableDragonSettings));
		}
		if (TutorialManager.Instance.IsTutorialActive() && isActive)
		{
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.1f;
			waitForSecondsUpdate.Callback = delegate
			{
				background.SetActive(isActive);
				animationMoveUI.enabled = true;
				animationMoveUI.Play(isActive);
			};
		}
		else
		{
			background.SetActive(isActive);
			animationMoveUI.enabled = true;
			animationMoveUI.Play(isActive);
		}
		ProxyPadController.Instance.PadControlManager.UnlockPressed();
		if (isActive)
		{
			TutorialManager.Instance.ThrowEvent();
		}
		float x = cameraToDisplace.orthographicSize * animationMoveUI.to.x;
		animationMoveNodeMap.enabled = true;
		animationMoveNodeMap.to.x = x;
		if (TutorialManager.Instance.IsTutorialActive() && isActive)
		{
			WaitForSecondsUpdate waitForSecondsUpdate2 = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate2.MaxTime = 0.1f;
			waitForSecondsUpdate2.Callback = delegate
			{
				animationMoveNodeMap.Play(isActive);
			};
		}
		else
		{
			animationMoveNodeMap.Play(isActive);
		}
	}

	public void AnimationDelegate()
	{
		if (ToggleAction != null)
		{
			UIController.Instance.UnLockBackButton();
			ToggleAction();
		}
		ToggleAction = null;
	}

	public void OpenRateApp()
	{
		PopupRateController popupRateController = (PopupRateController)UIController.Instance.Push(POPUP_TYPE.RATE_POPUP);
		popupRateController.SetMode(PopupRateController.Mode.Normal);
	}

	public void OpenSettings()
	{
		UIController.Instance.Push(POPUP_TYPE.SETTINGS);
	}

	public void OpenFaq()
	{
	}

	public void ToggleMusic()
	{
	}

	public void ToggleSound()
	{
	}

	public void GOInbox()
	{
		PopUpEffectInboxMessageCenter popUpEffectInboxMessageCenter = (PopUpEffectInboxMessageCenter)UIController.Instance.Push(POPUP_TYPE.INBOX_MESSAGE_CENTER);
		popUpEffectInboxMessageCenter.CloseResultCallback = (Action<PopUpEffectInboxMessageCenter.CloseResult>)Delegate.Combine(popUpEffectInboxMessageCenter.CloseResultCallback, new Action<PopUpEffectInboxMessageCenter.CloseResult>(OnClosedInboxPopup));
	}

	private void OnClosedInboxPopup(PopUpEffectInboxMessageCenter.CloseResult r)
	{
		if (r == PopUpEffectInboxMessageCenter.CloseResult.LobbyProgressiveInvite)
		{
			Toogle(true, NodemapScenesController.GoBackAndClaimProgressiveInvite);
		}
	}

	public void GOInboxFromOutsideSidePanel()
	{
		if (isActive)
		{
			if (!UIController.Instance.IsTopViewController(POPUP_TYPE.INBOX_MESSAGE_CENTER))
			{
				GOInbox();
			}
		}
		else
		{
			Toogle(false, GOInbox);
		}
	}

	public void ShowSettings()
	{
		UIController.Instance.Push(POPUP_TYPE.SETTINGS);
	}

	private void connectedToFacebook(bool isConnected)
	{
		if (containerNoConnectedToFacebook != null)
		{
			containerNoConnectedToFacebook.SetActive(!isConnected);
		}
		if (containerConnectedToFacebook != null)
		{
			containerConnectedToFacebook.SetActive(isConnected);
		}
	}

	public void connectToFacebook(Action callback)
	{
		if (!UIController.Instance.ShowSpin("tid_fb_facebook_login", GameData.Instance.GetGlobalByKey("facebook_block_timeout").AsInt, delegate
		{
			OnErrorConnect();
		}))
		{
			return;
		}
		EventTrackerHelper.LinkExternalPlatform("side_panel", "facebook");
		HttpConnectionManager.Instance.FacebookLogin(delegate
		{
			UpdateResponseUpdateInboxMessages();
			if (callback != null)
			{
				callback();
			}
		});
	}

	private void UpdateResponseUpdateInboxMessages()
	{
		if (!(this == null))
		{
			if (HttpConnectionManager.Instance.FacebookIsConnected())
			{
				OnSuccessConnect();
				UIController.Instance.HideSpin();
			}
			else
			{
				OnErrorConnect();
			}
		}
	}

	public void diconnectFacebook()
	{
		if (HttpConnectionManager.Instance.FacebookIsConnected() && UIController.Instance.ShowSpin("tid_fb_facebook_logout"))
		{
			HttpConnectionManager.Instance.FacebookLogout();
			NodemapScenesController.Instance.InitScreenUI.ReloadInitScreen();
			OnSuccessDisconnect();
			UIController.Instance.HideSpin();
		}
	}

	public void OnPressedInviteFriends()
	{
		InviteFriends("SidePanel", null);
	}

	private void CreateParticleInfo(string text)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelParticleText"), base.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.GetChild(0).GetComponentInChildren<UILabel>().SetKey(text);
	}

	private void OpenGachaAfterToggle()
	{
		NodemapScenesController.Instance.OpenGachaScene(_fbInviteSource);
	}

	private void OnSuccessConnect()
	{
		CreateParticleInfo("tid_login_fb_success");
		UIController.Instance.UnLockBackButton();
	}

	private void OnErrorConnect()
	{
		UIController.Instance.HideSpin();
		CreateParticleInfo("tid_login_fb_canceled");
		UIController.Instance.UnLockBackButton();
	}

	private void OnSuccessDisconnect()
	{
		CreateParticleInfo("tid_logout_fb_success");
		UIController.Instance.UnLockBackButton();
	}

	private void checkFacebookConexion()
	{
		if (HttpConnectionManager.Instance != null)
		{
			connectedToFacebook(HttpConnectionManager.Instance.FacebookIsConnected());
		}
	}

	public void InviteFriends(string source, Action callback)
	{
		_fbInviteSource = source;
		SuccessCallback = callback;
		FacebookInviteHelper.Instance.Invite(source, OnFacebookInviteResult, base.transform.position);
	}

	private void OnFacebookInviteResult(bool success, int amount)
	{
		if (success)
		{
			if (UserState.Instance.ViralGachaAvailableTimeLeft <= 0f && UserState.Instance.ViralGachaAvailable)
			{
				if (isActive)
				{
					Toogle(true, OpenGachaAfterToggle);
				}
				else
				{
					OpenGachaAfterToggle();
				}
			}
			if (SuccessCallback != null)
			{
				SuccessCallback();
			}
		}
		UIController.Instance.UnLockBackButton();
	}
}
