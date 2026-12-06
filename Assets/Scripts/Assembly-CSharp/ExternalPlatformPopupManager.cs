using System;
using SocialPoint.Login;
using UnityEngine;

public class ExternalPlatformPopupManager : MonoBehaviour
{
	private static ExternalPlatformPopupManager _instance;

	public static ExternalPlatformPopupManager Instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("ExternalPlatformPopupManager");
				_instance = gameObject.AddComponent<ExternalPlatformPopupManager>();
			}
			return _instance;
		}
	}

	public event EventHandler<ExternalPlatromConfirmLinkResult> ExternalPlarformLinkResult;

	public event EventHandler<CommandErrorResult> CommandErrorResult;

	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public void UseExternalPlatform(bool use)
	{
		if (this.ExternalPlarformLinkResult != null)
		{
			this.ExternalPlarformLinkResult(this, new ExternalPlatromConfirmLinkResult(use));
		}
	}

	public void ShowPopupExternalPlatform(LinkConfirmType type)
	{
		if (TutorialManager.Instance.IsTutorialRunningOnTopOfExternalPlatform() && !UnityEngine.Object.FindObjectOfType<GUIStart>())
		{
			TutorialManager.Instance.SetSpecialCallbackAfterTutorial(delegate
			{
				ShowExternalPlatormPopup(type);
			});
		}
		else
		{
			ShowExternalPlatormPopup(type);
		}
	}

	private void ShowExternalPlatormPopup(LinkConfirmType type)
	{
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowExternalPlatormPopup(type);
		}
	}

	public void ShowPopUpConnection(PopUpEffectInformation.TypeInformation info)
	{
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(info);
		}
	}

	public void ShowPopupExternalPlatformAlreadyLinkedAccount()
	{
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowPopupExternalPlatformAlreadyLinkedAccount();
		}
	}

	public void CommandErrorConnection(bool connected)
	{
		if (this.CommandErrorResult != null)
		{
			this.CommandErrorResult(this, new CommandErrorResult(connected));
		}
	}
}
