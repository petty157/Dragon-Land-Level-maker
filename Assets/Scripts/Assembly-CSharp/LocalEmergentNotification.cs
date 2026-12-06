using UnityEngine;

public class LocalEmergentNotification : InboxMessage
{
	private string _spriteName = string.Empty;

	private string _infoText = string.Empty;

	private Vector2 _size = Vector3.zero;

	private bool changeSize;

	public UITexture imageSprite;

	public void ReloadParams(string infoText, string spriteName)
	{
		ReloadParams(infoText, spriteName, new Vector2(imageSprite.width, imageSprite.height));
	}

	public void ReloadParams(string infoText, string spriteName, Vector2 size)
	{
		_infoText = infoText;
		_spriteName = spriteName;
		_size = size;
		ShowMessageElements();
	}

	private string GetTitle()
	{
		MessageElement.EmergentNotifType notificationType = element.notificationType;
		if (notificationType == MessageElement.EmergentNotifType.TOURNAMENT_GOAL)
		{
			return "tid_title_tournament_goal";
		}
		return string.Empty;
	}

	private string GetNotificationText()
	{
		MessageElement.EmergentNotifType notificationType = element.notificationType;
		if (notificationType == MessageElement.EmergentNotifType.TOURNAMENT_GOAL)
		{
			string arg = PrototypeHelper.FormatValueWithPoints(GameData.Instance.GetTournamentsGoalsById(element.messageId).Requirements[UserState.Instance.CurrentTournamentCategoryType].Value);
			NetworkBoosterType key = GameData.Instance.GetTournamentsGoalsById(element.messageId).Requirements[UserState.Instance.CurrentTournamentCategoryType].Key;
			return string.Format(ServiceLocator.Instance.LocalizationManager.GetWord(_infoText), arg, GetBoosterName(key));
		}
		return string.Empty;
	}

	private string GetBoosterName(NetworkBoosterType booster)
	{
		string result = string.Empty;
		if (booster != NetworkBoosterType.NONE)
		{
			string key = "tid_nbt_" + booster.ToString().ToLower();
			string word = ServiceLocator.Instance.LocalizationManager.GetWord(key);
			result = word;
		}
		return result;
	}

	public override void ShowMessageElements()
	{
		imageSprite.mainTexture = Resources.Load(_spriteName) as Texture;
		MessageSubject.SetKey(GetTitle());
		MessageBody.SetText(GetNotificationText());
		changeSize = true;
	}

	private void ReloadSize()
	{
		imageSprite.width = (int)_size.x;
		imageSprite.height = (int)_size.y;
	}

	public override void OnClickButtonAccept()
	{
	}

	public override void AcceptEffect()
	{
	}

	private void Update()
	{
		if (changeSize)
		{
			changeSize = false;
			ReloadSize();
		}
	}
}
