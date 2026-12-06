using UnityEngine;

public class GUIMainRewardRoom : MonoBehaviour
{
	public UIWidget containerReward;

	public UIWidget wellDoneWidget;

	public UILabel labelGiftToOpen;

	public UIWidget backgroundTitle;

	private void Start()
	{
		GameRoomRewardController.instance.GUIMain = this;
		Reset();
		UpdateNumReward();
	}

	public void Reset()
	{
		wellDoneWidget.gameObject.SetActive(false);
		labelGiftToOpen.gameObject.SetActive(true);
		backgroundTitle.gameObject.SetActive(true);
	}

	public void UpdateNumReward()
	{
		labelGiftToOpen.SetKey("tid_reward_room_gift", false, (GameRoomRewardController.instance.RewardToOpen - GameRoomRewardController.instance.RewardOpened).ToString());
	}

	public void InstantiateParticleReward(ResourceData data)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("PanelFeedReward")) as GameObject;
		gameObject.transform.SetParent(containerReward.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.GetComponentInChildren<UILabel>().SetText("x" + PrototypeHelper.FormatValueWithPoints(data.Value));
		gameObject.transform.GetComponentInChildren<UISprite>().spriteName = GameResourcesManager.GetIconResource(data);
	}

	public void HideTitle()
	{
		labelGiftToOpen.gameObject.SetActive(false);
		backgroundTitle.gameObject.SetActive(false);
	}

	public void AppearRewards()
	{
		wellDoneWidget.gameObject.SetActive(true);
	}
}
