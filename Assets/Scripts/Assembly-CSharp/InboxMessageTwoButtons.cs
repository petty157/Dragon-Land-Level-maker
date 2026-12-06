public class InboxMessageTwoButtons : InboxMessage
{
	public UISprite ButtonAcceptSprite;

	public UISprite ButtonCancelSprite;

	public virtual void OnClickButtonCancel()
	{
		DisableButtons();
		CancelEffect();
		RemoveMessageCancel();
	}

	public virtual void CancelEffect()
	{
	}

	public virtual void RemoveMessageCancel()
	{
		SetCancelCommand();
		InboxMessageCenter.Instance.RemoveMessageFromMessageCenterPopup(element, null);
	}

	public override void DisableButtons()
	{
		if (ButtonAcceptLabel != null)
		{
			UIButton component = ButtonAcceptSprite.parent.GetComponent<UIButton>();
			if (component != null)
			{
				component.isEnabled = false;
				component.SetState(UIButtonColor.State.Disabled, true);
			}
		}
		if (ButtonCancelSprite != null)
		{
			UIButton component2 = ButtonCancelSprite.parent.GetComponent<UIButton>();
			if (component2 != null)
			{
				component2.isEnabled = false;
				component2.SetState(UIButtonColor.State.Disabled, true);
			}
		}
	}
}
