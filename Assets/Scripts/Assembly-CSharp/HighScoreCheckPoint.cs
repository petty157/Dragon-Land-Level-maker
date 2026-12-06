using System;
using UnityEngine;

public class HighScoreCheckPoint : MonoBehaviour
{
	private enum AnimationState
	{
		START = 0,
		PARTICLES = 1,
		SHOW_INFO = 2,
		FINISH = 3,
		OUT = 4
	}

	public GameObject rootGO;

	public UILabel ReachedLabel;

	public UILabel ScoreLabel;

	public UISprite GemSprite;

	public UISprite CheckSprite;

	private AnimationState _state;

	private float _time;

	private float _timeToShowParticles = 0.4f;

	private float _timeToWaitChangeImages = 0.2f;

	private float _timeToWaitNextPoint = 0.4f;

	private Action<int> _callback;

	private int _index;

	private int _wayPoint;

	public void Init(int wayPoint, bool doAnimation = false)
	{
		_wayPoint = wayPoint;
		_state = AnimationState.OUT;
		ReachedLabel.SetKey("tid_high_score_reach_next_waypoint", false, PrototypeHelper.FormatValueWithPoints(wayPoint));
		GemSprite.spriteName = GameData.Instance.GetWayPointSprite(wayPoint);
		if (doAnimation)
		{
			GemSprite.gameObject.SetActive(true);
			CheckSprite.gameObject.SetActive(false);
			return;
		}
		if (UserState.Instance.IsWaypointCleared(wayPoint))
		{
			GemSprite.gameObject.SetActive(false);
			CheckSprite.gameObject.SetActive(true);
			return;
		}
		GemSprite.gameObject.SetActive(true);
		CheckSprite.gameObject.SetActive(false);
		ScoreLabel.gameObject.SetActive(true);
		ScoreLabel.SetText("+" + PrototypeHelper.FormatValueWithPoints(GameData.Instance.GetGoldRewardFastTrack(_wayPoint)));
	}

	public void AnimateWayPoint(int i, Action<int> callback)
	{
		_index = i;
		_callback = callback;
		_time = 0f;
		_state = AnimationState.START;
	}

	private void Update()
	{
		switch (_state)
		{
		case AnimationState.START:
			_time += Time.deltaTime;
			if (_time >= _timeToShowParticles)
			{
				_state = AnimationState.PARTICLES;
			}
			break;
		case AnimationState.PARTICLES:
		{
			GemSprite.gameObject.SetActive(false);
			CheckSprite.gameObject.SetActive(true);
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FRUIT_GUI, CheckSprite.transform.position);
			if (gameObject != null)
			{
				gameObject.transform.parent = CheckSprite.transform;
				gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
			}
			_time = 0f;
			_state = AnimationState.SHOW_INFO;
			break;
		}
		case AnimationState.SHOW_INFO:
			_time += Time.deltaTime;
			if (_time >= _timeToWaitChangeImages)
			{
				ShowInfoParticleInfo();
				_time = 0f;
				_state = AnimationState.FINISH;
			}
			break;
		case AnimationState.FINISH:
			_time += Time.deltaTime;
			if (_time >= _timeToWaitNextPoint)
			{
				if (_callback != null)
				{
					_callback(_index);
				}
				_time = 0f;
				_state = AnimationState.OUT;
			}
			break;
		case AnimationState.OUT:
			break;
		}
	}

	public void ShowInfoParticleInfo()
	{
		Vector3 position = CheckSprite.transform.position;
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load("PanelFeedDragon2"), position, Quaternion.identity) as GameObject;
		gameObject.transform.parent = rootGO.transform;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer4);
		gameObject.GetComponentInChildren<UILabel>().SetText("+" + GameData.Instance.GetWayPointReward(_wayPoint));
		gameObject.GetComponentInChildren<UISprite>().spriteName = GameData.Instance.GetWayPointSprite(_wayPoint);
		UnityEngine.Object.Destroy(gameObject, _timeToWaitNextPoint);
	}
}
