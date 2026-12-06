using UnityEngine;

public class FriendNodeController : MonoBehaviour
{
	public UITexture uiAvatarTexture;

	private string _userId;

	private bool _isTextureDone;

	public void Init(string userId)
	{
		_userId = userId;
		if ((bool)SocialPictureManager.Instance)
		{
			SocialPictureManager.Instance.getAvatar(_userId, setTexture);
		}
	}

	private void OnDestroy()
	{
		if (_isTextureDone && (bool)SocialPictureManager.Instance)
		{
			SocialPictureManager.Instance.cancelGetAvatar(_userId, setTexture);
		}
	}

	private void setTexture(Texture texture)
	{
		uiAvatarTexture.mainTexture = texture;
		_isTextureDone = true;
	}
}
