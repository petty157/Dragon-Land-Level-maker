using UnityEngine;

public class BadgePotionExpController : MonoBehaviour
{
	public PlaceBadgePotion place;

	public GameObject badge;

	private void OnEnable()
	{
		if (place == PlaceBadgePotion.DRAGON_BUTTON)
		{
			badge.SetActive(UserState.Instance.CheckAnyDragonCanUpgrade());
		}
	}

	public void AskBadge(int dragonID)
	{
		badge.SetActive(UserState.Instance.CheckDragonCanUpgrade(dragonID));
	}
}
