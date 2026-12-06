using UnityEngine;

public class MultiplayerGoalUIController : MonoBehaviour
{
	public UILabel goalLabel;

	public UILabel progresLabel;

	public UILabel amountReward;

	public UISprite typeReward;

	public UISprite tick;

	public UISprite spriteBack;

	public void Init(MPTournamentGoalData data)
	{
		spriteBack.spriteName = ((!data.Achieved(UserState.Instance.CurrentTournamentCategoryType)) ? "green_background" : "greenDark_background");
		tick.gameObject.SetActive(data.Achieved(UserState.Instance.CurrentTournamentCategoryType));
		goalLabel.SetKey(data.GoalDescription);
		progresLabel.SetText("(" + PrototypeHelper.FormatValueWithPoints(data.GoalProgress) + "/" + PrototypeHelper.FormatValueWithPoints(data.Requirements[UserState.Instance.CurrentTournamentCategoryType].Value) + ")");
		ResourceData resourceData = data.Rewards[UserState.Instance.CurrentTournamentCategoryType];
		amountReward.SetText(PrototypeHelper.FormatValueWithPoints(resourceData.Value));
		typeReward.spriteName = GameResourcesManager.GetIconResource(resourceData);
	}
}
