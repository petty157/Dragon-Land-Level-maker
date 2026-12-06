using UnityEngine;

public class PopUpPlayKeyContainerController : MonoBehaviour
{
	private const float kRemark = 0.5f;

	public UILabel labelPlay;

	public UILabel labelKeyObtainer;

	public UILabel labelObtainReward;

	public UILabel textPassLevelReward;

	public UIButton buttonPlay;

	public UIWidget buttonPlayUnlock;

	public GameObject KeyPrefab;

	public GameObject GiftPrefab;

	public UISprite Remark;

	private bool _haveRemark;

	private int _currentLevel;

	private bool _isRewardRoom;

	private float _deltaTime;

	public void Init(int level)
	{
		_currentLevel = level;
		_isRewardRoom = GameData.Instance.GetRewardRoomByLevel(_currentLevel) != null;
		if (UserState.Instance.Keys < GameData.Instance.GetLevelById(_currentLevel).KeysRequired && NodeMapHelper.IsRequiredToSpendKeys(_currentLevel))
		{
			buttonPlay.gameObject.SetActive(false);
			buttonPlayUnlock.gameObject.SetActive(true);
			_haveRemark = true;
			labelKeyObtainer.color = Color.red;
			labelKeyObtainer.applyGradient = false;
			TweenScale[] components = labelKeyObtainer.GetComponents<TweenScale>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].PlayForward();
			}
		}
		if (!NodeMapHelper.IsRequiredToSpendKeys(_currentLevel))
		{
			labelPlay.SetKey("Play");
			GiftPrefab.gameObject.SetActive(true);
			KeyPrefab.gameObject.SetActive(false);
			int lengthResources = GameData.Instance.GetRewardRoomByLevel(_currentLevel).LengthResources;
			int num = 0;
			if (UserState.Instance.GetLevelUserStateById(_currentLevel).IsComplete)
			{
				num = lengthResources;
				buttonPlay.gameObject.SetActive(false);
				textPassLevelReward.gameObject.SetActive(true);
			}
			labelKeyObtainer.SetKey("tid_powerup_remaining_uses", false, num.ToString(), lengthResources.ToString());
			labelObtainReward.SetKey("tid_popupplay_open_gifts");
		}
		else
		{
			labelPlay.SetKey("tid_unlock_button_play");
			int keysRequired = GameData.Instance.GetLevelById(_currentLevel).KeysRequired;
			int keys = UserState.Instance.Keys;
			GiftPrefab.gameObject.SetActive(false);
			KeyPrefab.gameObject.SetActive(true);
			labelKeyObtainer.SetKey("tid_powerup_remaining_uses", false, keys.ToString(), keysRequired.ToString());
			labelObtainReward.SetKey("tid_objects_needed_popup_play");
		}
	}

	public void Unlock()
	{
		labelPlay.SetKey("Play");
		if (_isRewardRoom)
		{
			int lengthResources = GameData.Instance.GetRewardRoomByLevel(_currentLevel).LengthResources;
			labelKeyObtainer.SetKey("tid_powerup_remaining_uses", false, "0", lengthResources.ToString());
			labelObtainReward.SetKey("tid_node_info_popup_find_object");
		}
		AchievementController.Instance.UnlockNode();
	}

	public void OnRestoreGift()
	{
		GiftPrefab.transform.localScale = Vector3.one * 320f;
	}

	private void Update()
	{
		if (_haveRemark)
		{
			_deltaTime += Time.deltaTime;
			Remark.fillAmount = Mathf.Min(_deltaTime / 0.5f, 1f);
			if (_deltaTime > 0.5f)
			{
				_haveRemark = false;
			}
		}
	}
}
