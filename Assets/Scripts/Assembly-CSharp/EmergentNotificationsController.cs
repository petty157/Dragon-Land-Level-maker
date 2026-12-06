using System;
using System.Collections;
using UnityEngine;

public class EmergentNotificationsController : MonoBehaviour
{
	private const float kTimeToWaitToShowNotification = 0.1f;

	private const float kTimeToShowHideNotification = 0.25f;

	private const float kTimeToViewNotification = 3f;

	private const float kTimeToDestroyNotification = 0.5f;

	private static EmergentNotificationsController _instance;

	public UIWidget notificationsPanel;

	public MessageElement actualElement;

	public static EmergentNotificationsController Instance
	{
		get
		{
			return _instance;
		}
	}

	public static bool IsValid
	{
		get
		{
			return _instance != null;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void OnEnable()
	{
		if ((bool)InboxMessageCenter.Instance)
		{
			InboxMessageCenter.Instance.ResetTimerNotification();
		}
	}

	public void RemoveActualNotification()
	{
		if (actualElement != null)
		{
			StartCoroutine(DestroyEmergentNotification(actualElement, false));
		}
	}

	public void RemoveEmergentNotification(MessageElement element, bool useAlpha)
	{
		StartCoroutine(DestroyEmergentNotification(element, useAlpha));
	}

	public void ForceRemoveVisualGO()
	{
		if (actualElement != null && actualElement.visualGO != null)
		{
			UnityEngine.Object.Destroy(actualElement.visualGO);
			actualElement = null;
		}
	}

	private IEnumerator DestroyEmergentNotification(MessageElement element, bool useAlpha)
	{
		if (element.visualGO != null)
		{
			if (useAlpha)
			{
				TweenAlpha.Begin(element.visualGO, 0.4f, 0f);
				yield return new WaitForSeconds(0.5f);
			}
			UnityEngine.Object.Destroy(element.visualGO);
		}
		GameData.Instance.GetMessageData().RemoveNotificationMessage(element);
		actualElement = null;
	}

	public void ShowEmergentNotification(MessageElement element, GameObject prefab, bool enableButtons)
	{
		actualElement = element;
		if (!prefab)
		{
			if (InboxMessageCenter.Instance != null)
			{
				InboxMessageCenter.Instance.RemoveEmergentNotification(element, false);
			}
			return;
		}
		element.visualGO = UnityEngine.Object.Instantiate(prefab);
		element.visualGO.transform.parent = notificationsPanel.transform;
		element.visualGO.transform.localPosition = Vector3.zero;
		element.visualGO.transform.localRotation = Quaternion.identity;
		element.visualGO.transform.localScale = Vector3.one;
		element.visualGO.transform.ChangeLayerAndChildrens(DLUIController.GUILayer6);
		InboxMessage component = element.visualGO.GetComponent<InboxMessage>();
		if (component != null)
		{
			component.IsEmergentNotification = true;
			component.Init(element);
			if (!enableButtons)
			{
				component.DisableButtons();
			}
			if (element.notificationType == MessageElement.EmergentNotifType.TOURNAMENT_GOAL)
			{
				MPTournamentGoalData tournamentsGoalsById = GameData.Instance.GetTournamentsGoalsById(element.messageId);
				LocalEmergentNotification component2 = element.visualGO.GetComponent<LocalEmergentNotification>();
				if ((bool)component2)
				{
					component2.ReloadParams(tournamentsGoalsById.NotifText, "gr-flag_notif", new Vector2(120f, 120f));
				}
			}
		}
		StartCoroutine(ShowNotification(element, notificationsPanel.gameObject, CloseNotification));
	}

	private void CloseNotification(MessageElement element)
	{
		if (this != null && InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.RemoveEmergentNotification(element, false);
		}
	}

	private IEnumerator ShowNotification(MessageElement element, GameObject Panel, Action<MessageElement> OnComplete)
	{
		yield return new WaitForSeconds(0.1f);
		if (element.visualGO != null)
		{
			TweenPosition.Begin(element.visualGO, 0.25f, element.visualGO.transform.position + Vector3.down * 120f);
			yield return new WaitForSeconds(3f);
		}
		if (element.visualGO != null)
		{
			TweenPosition.Begin(element.visualGO, 0.25f, Panel.transform.position);
			yield return new WaitForSeconds(0.5f);
		}
		if (element.visualGO != null)
		{
			OnComplete(element);
		}
	}
}
