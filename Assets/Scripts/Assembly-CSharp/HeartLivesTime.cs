using UnityEngine;

public class HeartLivesTime : MonoBehaviour
{
	public UILabel ActualLifes;

	public UILabel TimeLeftForNextLife;

	public UIWidget HeartPlus;

	public UISprite SpriteHeart;

	private void Start()
	{
		if (!UserState.IsValid || UserState.Instance == null || GameData.Instance == null)
		{
			return;
		}
		if (TimeLeftForNextLife != null)
		{
			TimeLeftForNextLife.SetText(PrototypeHelper.FormatTimeMinSec(UserState.Instance.GetNextLifeTimeLeft()));
		}
		FillHeart();
	}

	private void Update()
	{
		if (!UserState.IsValid)
		{
			return;
		}
		if (!(NodemapScenesController.Instance != null) || (NodemapScenesController.Instance.commonElementsObj != null && NodemapScenesController.Instance.commonElementsObj.updateGui))
		{
			if (TimeLeftForNextLife != null)
			{
				if (UserState.Instance.Lives < UserState.Instance.MaxLivesToRegenerate)
				{
					TimeLeftForNextLife.SetText(PrototypeHelper.FormatTimeMinSec(UserState.Instance.GetNextLifeTimeLeft()));
				}
				else
				{
					TimeLeftForNextLife.SetKey("MaxLives");
				}
			}
			if (ActualLifes != null)
			{
				ActualLifes.SetText("x" + UserState.Instance.Lives);
			}
			FillHeart();
		}
	}

	private void FillHeart()
	{
		if (SpriteHeart != null && UserState.IsValid)
		{
			SpriteHeart.fillAmount = ((!UserState.Instance.HasNoLives) ? 1f : 0f);
		}
	}

	public GameObject GetHeartsForFade()
	{
		if (HeartPlus != null)
		{
			HeartPlus.gameObject.SetActive(true);
			return HeartPlus.gameObject;
		}
		return null;
	}

	public void ReleaseHeartsForFade()
	{
		if (HeartPlus != null)
		{
			HeartPlus.gameObject.SetActive(false);
		}
	}
}
