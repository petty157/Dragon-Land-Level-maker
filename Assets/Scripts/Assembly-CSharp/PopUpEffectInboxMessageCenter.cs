using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopUpEffectInboxMessageCenter : ViewController
{
	public enum CloseResult
	{
		Null = 0,
		LobbyProgressiveInvite = 1
	}

	public delegate CloseResult CloseWithResult();

	private const float _messageRemoveTime = 0.3f;

	public UIGrid Grid;

	public UIPanel PanelEffect;

	public UILabel MessageNumber;

	public GameObject Spinner;

	public Action<CloseResult> CloseResultCallback;

	private bool _resourcesMessagesClaimed;

	public static PopUpEffectInboxMessageCenter Create()
	{
		GameObject original = Resources.Load("Popups/PopUpInboxMessageCenter") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		PopUpEffectInboxMessageCenter component = gameObject.GetComponent<PopUpEffectInboxMessageCenter>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		InboxMessageCenter.Instance.PopUpEffectInboxMessageCenter = this;
		InboxMessageCenter.Instance.ForceGetMessagesFromServer();
	}

	public void ActivateSpinner(bool activate)
	{
		Spinner.SetActive(activate);
	}

	public void AddMessage(MessageElement element, GameObject prefab)
	{
		InboxMessage component = (element.visualGO = NGUITools.AddChild(Grid.gameObject, prefab)).GetComponent<InboxMessage>();
		if (component != null)
		{
			component.Init(element);
		}
		Grid.Reposition();
	}

	public void RemoveMessage(MessageElement element, CloseWithResult closeWithResult)
	{
		StartCoroutine(RemoveMessageAnim(element, closeWithResult));
	}

	private IEnumerator RemoveMessageAnim(MessageElement element, CloseWithResult closeWithResult)
	{
		if (element != null && element.visualGO != null)
		{
			element.visualGO.transform.parent = null;
			TweenAlpha.Begin(element.visualGO, 0.15f, 0f);
			TweenPosition.Begin(element.visualGO, 0.3f, element.visualGO.transform.position + Vector3.left * 5f);
			int messageNumber = GameData.Instance.GetMessageData().TotalMessages();
			if (messageNumber > 0)
			{
				messageNumber--;
			}
			UpdateMessagesNumber(messageNumber, false);
			InboxMessageCenter.Instance.UpdateMessagesInScreen(messageNumber, false);
			yield return new WaitForSeconds(0.3f);
			NGUITools.Destroy(element.visualGO);
			Grid.Reposition();
		}
		if (element != null)
		{
			if (element.IsRewardedMessage)
			{
				_resourcesMessagesClaimed = true;
			}
			GameData.Instance.GetMessageData().RemoveMessage(element);
			GameData.Instance.GetMessageData().RemoveNotificationMessage(element);
		}
		if (closeWithResult != null)
		{
			OnClose(closeWithResult());
		}
		else if (GameData.Instance.GetMessageData().TotalMessages() == 0)
		{
			OnClose(CloseResult.Null);
		}
	}

	public void OnClose(CloseResult result)
	{
		OnClose();
		if (CloseResultCallback != null)
		{
			CloseResultCallback(result);
		}
	}

	public void ShowAcceptElementEffect(InboxMessage message)
	{
		PanelEffect.transform.position = message.ParticleSpawnPoint.transform.position;
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load("PanelFeedDragon")) as GameObject;
		gameObject.transform.parent = InboxMessageCenter.Instance.PopUpEffectInboxMessageCenter.PanelEffect.transform;
		gameObject.transform.localPosition = Vector3.zero + Vector3.forward;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer4);
		gameObject.GetComponentInChildren<UILabel>().SetText("+" + PrototypeHelper.FormatValueWithPoints(message.ElementNumber));
		gameObject.GetComponentInChildren<UISprite>().spriteName = message.ElementSpriteName;
		UnityEngine.Object.Destroy(gameObject, 0.5f);
	}

	public void UpdateMessagesNumber(int number, bool isAdding)
	{
		MessageNumber.SetText(number.ToString());
		if (isAdding)
		{
			StartCoroutine(ShowUpdateMessageNumber());
		}
	}

	private IEnumerator ShowUpdateMessageNumber()
	{
		if (MessageNumber.parent.gameObject != null)
		{
			iTween.ScaleTo(MessageNumber.parent.gameObject, iTween.Hash("scale", new Vector3(1.5f, 1.5f, 1f), "time", 0.3f, "easetype", "EaseOutQuad", "ignoretimescale", true));
		}
		yield return new WaitForSeconds(0.3f);
		if (MessageNumber.parent.gameObject != null)
		{
			iTween.ScaleTo(MessageNumber.parent.gameObject, iTween.Hash("scale", new Vector3(1f, 1f, 1f), "time", 0.3f, "easetype", "EaseOutQuad", "ignoretimescale", true));
		}
	}

	public override void Close()
	{
		if (_resourcesMessagesClaimed)
		{
			CommandHelper.Send();
		}
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.RemoveAllMessages(true);
			InboxMessageCenter.Instance.UpdateMessagesInScreen(false);
		}
		base.Close();
	}

	private void OnEnable()
	{
		if (InboxMessageCenter.Instance.NewsMessage != null)
		{
			InboxMessageCenter.Instance.RemoveNewsMessage();
		}
		List<Transform> childList = Grid.GetChildList();
		for (int i = 0; i < childList.Count; i++)
		{
			if (childList[i] != null)
			{
				InboxMessage component = childList[i].GetComponent<InboxMessage>();
				if (component != null)
				{
					component.EnableButtons();
				}
			}
		}
	}
}
