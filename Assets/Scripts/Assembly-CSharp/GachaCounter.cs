using UnityEngine;

public class GachaCounter : MonoBehaviour
{
	public UISprite spriteCounter;

	public UILabel labelCounter;

	public CrystalButtonAnimationController crbac;

	private void Update()
	{
		if (!UserState.IsValid) return;
		if (UserState.Instance.FreeGachaIsUnlocked)
		{
			spriteCounter.gameObject.SetActive(true);
			if (UserState.Instance.FreeGachaAvailable || UserState.Instance.ViralGachaAvailable)
			{
				labelCounter.SetKey("tid_gifting_gift_ready");
			}
			else
			{
				labelCounter.SetText(PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.FreeGachaAvailableTimeLeft));
			}
		}
		else
		{
			spriteCounter.gameObject.SetActive(false);
		}
	}
}
