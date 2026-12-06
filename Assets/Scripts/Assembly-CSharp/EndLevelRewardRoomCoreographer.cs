using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class EndLevelRewardRoomCoreographer : MonoBehaviour
{
	private const float kTimeCoreoReward = 0.5f;

	private const float kOffsetTime = 1.5f;

	private const float kTimeMovement = 0.05f;

	public GameObject wellDoneParent;

	public GameObject wellDoneLabel;

	public GameObject wonLabel;

	public GameObject DummyAppearReward;

	public UIGrid grid;

	public GameObject cell;

	public GameObject particle;

	public GameObject particleConfeti;

	public Collider tapScreen;

	public UILabel tapSkipLabel;

	public Transform confetiParent;

	private List<GameObject> _rewards = new List<GameObject>();

	private void Reset()
	{
		tapSkipLabel.gameObject.SetActive(false);
		wellDoneParent.GetComponent<TweenScale>().ResetToBeginning();
		wellDoneParent.GetComponent<TweenPosition>().ResetToBeginning();
		wellDoneLabel.GetComponent<TweenPosition>().ResetToBeginning();
		wellDoneLabel.GetComponent<TweenScale>().ResetToBeginning();
		wonLabel.gameObject.SetActive(false);
		particle.GetComponent<ParticleSystem>().Stop();
		particleConfeti.GetComponent<ParticleSystem>().Stop();
		wellDoneParent.GetComponent<TweenScale>().PlayForward();
		_rewards.Clear();
		for (int i = 0; i < grid.transform.childCount; i++)
		{
			if (grid.transform.GetChild(i) != cell.transform)
			{
				Object.Destroy(grid.transform.GetChild(i).gameObject);
			}
		}
	}

	private void Start()
	{
		UIController.Instance.LockBackButton();
		Reset();
		wellDoneParent.GetComponent<TweenScale>().PlayForward();
		StartCoroutine(AppearConfeti());
	}

	public void OnWellDoneDownAppearFinish()
	{
		wellDoneParent.GetComponent<TweenRelativePosition>().SetInfo();
		wellDoneParent.GetComponent<TweenPosition>().PlayForward();
		wellDoneLabel.GetComponent<TweenScale>().PlayForward();
	}

	public void OnWellDownInPosition()
	{
		particle.gameObject.SetActive(true);
		particleConfeti.gameObject.SetActive(true);
		particleConfeti.GetComponent<ParticleSystem>().Play();
		particle.GetComponent<ParticleSystem>().Play();
		StartCoroutine(WaitAndAppear());
	}

	public void OnAppearRewards()
	{
		AppearGridRewards();
	}

	private IEnumerator WaitAndAppear()
	{
		yield return new WaitForSeconds(1f);
		wonLabel.gameObject.SetActive(true);
		OnAppearRewards();
	}

	private IEnumerator AppearConfeti()
	{
		yield return new WaitForSeconds(0.5f);
		for (int i = confetiParent.childCount - 1; i >= 0; i--)
		{
			confetiParent.GetChild(i).gameObject.SetActive(true);
			yield return new WaitForSeconds(0.5f);
		}
		yield return new WaitForSeconds(1.5f);
		Object.Destroy(confetiParent.gameObject);
	}

	private IEnumerator WaitAndPopReward()
	{
		yield return new WaitForSeconds(0.5f);
		if (_rewards[0] != null)
		{
			_rewards[0].GetComponent<RewardCellController>().EndPosition = _rewards[0].transform.localPosition;
			_rewards[0].transform.position = DummyAppearReward.transform.position;
			_rewards[0].GetComponent<RewardCellController>().Init(0.5f * (float)_rewards.Count);
			MasterAudio.PlaySoundAndForget("EpisodeReward");
			yield return new WaitForSeconds(0.45f * (float)_rewards.Count * 1.5f);
		}
		for (int i = _rewards.Count - 1; i > 0; i--)
		{
			if (_rewards[i] != null)
			{
				_rewards[i].GetComponent<RewardCellController>().EndPosition = _rewards[i].transform.localPosition;
				_rewards[i].transform.position = DummyAppearReward.transform.position;
				_rewards[i].GetComponent<RewardCellController>().Init(0.5f * (float)_rewards.Count);
				MasterAudio.PlaySoundAndForget("EpisodeReward");
				yield return new WaitForSeconds(0.45f * (float)_rewards.Count * 1.5f);
			}
		}
	}

	private IEnumerator OnEnableTap(float time)
	{
		yield return new WaitForSeconds(time);
		tapScreen.enabled = true;
		tapSkipLabel.gameObject.SetActive(true);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(TapEndLevel);
		}
	}

	private void AppearGridRewards()
	{
		for (int i = 0; i < GameRoomRewardController.instance.RewardToOpen; i++)
		{
			GameObject gameObject = NGUITools.AddChild(grid.gameObject, cell);
			gameObject.SetActive(true);
			grid.Reposition();
			_rewards.Add(gameObject);
			gameObject.GetComponent<RewardCellController>().reward = GameRoomRewardController.instance.RewardRoom.GetResourceById(i);
			gameObject.transform.localScale = Vector3.zero;
		}
		StartCoroutine(OnEnableTap((float)_rewards.Count * 2f));
		StartCoroutine(WaitAndPopReward());
	}

	public void TapEndLevel()
	{
		ServiceLocator.Instance.AllowSync(true);
		DLTrackerHelper.StageCompletedDragons(GameRoomRewardController.instance.GetUsedDragons());
		UserState.Instance.LevelCompleteRewardRoom(GameRoomRewardController.instance.RewardRoom, (int)GameRoomRewardController.instance.GetTime(), GameRoomRewardController.instance.CurrentLife);
		HttpConnectionManager.Instance.UpdateCoinsScore(UserState.Instance.ScoreCoins);
		ServiceLocator.Instance.LoadInitScreen();
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.A))
		{
			Reset();
		}
	}
}
