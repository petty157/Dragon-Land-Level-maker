using UnityEngine;

public class RequestFriendCellController : MonoBehaviour
{
	public UILabel nameUser;

	public UITexture avatarTexture;

	public UISprite clickedSprite;

	private bool _isTextureDone;

	private string _userId;

	private bool _clicked = true;

	public bool IsClicked
	{
		get
		{
			return _clicked;
		}
	}

	public string UserId
	{
		get
		{
			return _userId;
		}
	}

	public void Init(string userId, string name)
	{
		_userId = userId;
		nameUser.SetText(name);
		if ((bool)SocialPictureManager.Instance)
		{
			SocialPictureManager.Instance.getAvatar(_userId, setTexture);
		}
	}

	private void setTexture(Texture texture)
	{
		avatarTexture.mainTexture = texture;
		_isTextureDone = true;
	}

	private void OnDestroy()
	{
		if (_isTextureDone && HttpConnectionManager.Instance.FacebookIsConnected() && (bool)SocialPictureManager.Instance)
		{
			SocialPictureManager.Instance.cancelGetAvatar(_userId, setTexture);
		}
	}

	public void ReloadChecked(bool clicked)
	{
		_clicked = clicked;
		clickedSprite.gameObject.SetActive(_clicked);
	}

	public void Clicked()
	{
		_clicked = !_clicked;
		clickedSprite.gameObject.SetActive(_clicked);
	}
}
