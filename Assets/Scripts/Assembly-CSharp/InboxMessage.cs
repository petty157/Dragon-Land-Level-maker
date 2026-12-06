using UnityEngine;

public class InboxMessage : MonoBehaviour
{
	public UITexture MessageImage;

	public UILabel MessageSubject;

	public UILabel MessageBody;

	public UILabel ButtonAcceptLabel;

	public UIPanel ParticleSpawnPoint;

	[HideInInspector]
	public int ElementNumber;

	[HideInInspector]
	public MessageElement element;

	[HideInInspector]
	public string ElementSpriteName;

	[HideInInspector]
	public bool IsEmergentNotification;

	[HideInInspector]
	public string TextureImage = string.Empty;

	public FriendPortrait friendPortrait;

	public virtual void Init(MessageElement _element)
	{
		element = _element;
		ShowMessageElements();
	}

	public virtual void ShowMessageElements()
	{
	}

	public virtual void RemoveMessage()
	{
		SetAcceptCommand();
		InboxMessageCenter.Instance.RemoveMessageFromMessageCenterPopup(element, null);
	}

	public virtual void OnErrorRequest()
	{
		EnableButtons();
	}

	public virtual void OnClickButtonAccept()
	{
		DisableButtons();
		AcceptEffect();
		RemoveMessage();
	}

	public virtual void AcceptEffect()
	{
	}

	public virtual void EnableButtons()
	{
		if (ButtonAcceptLabel != null)
		{
			UIButton component = ButtonAcceptLabel.parent.GetComponent<UIButton>();
			if (component != null)
			{
				component.isEnabled = true;
				component.SetState(UIButtonColor.State.Normal, true);
			}
		}
	}

	public virtual void DisableButtons()
	{
		if (ButtonAcceptLabel != null)
		{
			UIButton component = ButtonAcceptLabel.parent.GetComponent<UIButton>();
			if (component != null)
			{
				component.isEnabled = false;
				component.SetState(UIButtonColor.State.Disabled, true);
			}
		}
	}

	protected void SetFacebookPicture(Texture texture)
	{
		MessageImage.mainTexture = texture;
	}

	public virtual void GetMessagePicture()
	{
		if (HttpConnectionManager.Instance.FacebookIsConnected())
		{
			if (friendPortrait != null)
			{
				UserState.SocialFriend socialFriend = UserState.Instance.GetSocialFriend(element.senderId.ToString());
				if (socialFriend != null)
				{
					friendPortrait.SetFriend(socialFriend);
				}
				else
				{
					MessageImage.mainTexture = ResourcesEx.Load(TextureImage) as Texture;
				}
			}
		}
		else
		{
			MessageImage.mainTexture = ResourcesEx.Load(TextureImage) as Texture;
		}
	}

	protected string GetFacebookName(bool parent = false)
	{
		if (HttpConnectionManager.Instance.FacebookIsConnected())
		{
			string friendAlias = UserState.Instance.getFriendAlias(element.senderId.ToString());
			if (!string.IsNullOrEmpty(friendAlias))
			{
				if (parent)
				{
					return " (" + friendAlias + ")";
				}
				return friendAlias;
			}
		}
		return string.Empty;
	}

	public virtual void SetAcceptCommand()
	{
		CommandHelper.AddSentMessage(element.messageId);
		CommandHelper.ProcessingBackendMessageCommand(element.receiverId, element.messageId, true);
	}

	public virtual void SetCancelCommand()
	{
		CommandHelper.AddSentMessage(element.messageId);
		CommandHelper.ProcessingBackendMessageCommand(element.receiverId, element.messageId, false);
	}
}
