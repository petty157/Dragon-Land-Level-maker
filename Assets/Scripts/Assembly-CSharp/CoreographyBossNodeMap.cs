using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class CoreographyBossNodeMap : MonoBehaviour
{
	private enum PhaseMovement
	{
		DOWN = 0,
		WAIT_D = 1,
		WAIT_L = 2,
		WAIT_L_SECOND_TEXT = 3,
		LEFT_MIDDLE = 4,
		WAIT_L_BOSS = 5,
		WAIT_MIDDLE = 6,
		DOWN_CAGE = 7,
		LEFT_END = 8,
		UP = 9,
		END_FOCUS = 10,
		WAIT_END_FOCUS = 11,
		FOCUS_PLAYER = 12,
		NONE = 13
	}

	private const float kPercFirstMovement = 0.2f;

	private const float kPercDelay = 0.15f;

	private const float kPercSecondMovement = 0.4f;

	private const float kPercSecondDelay = 0.3f;

	private const float kPercThirdDelay = 0.15f;

	private const float kPercThirdMovement = 0.2f;

	private const float kOffsetPositionInCage = 0.2f;

	private const float kLerpCameraDragon = 1.6f;

	private float _timeMovement = 3f;

	private GameObject _endFocus;

	private Vector3 _startPointPlayer = Vector3.zero;

	private Vector3 _startPoint = Vector3.zero;

	private Vector3 _endPoint = Vector3.zero;

	private Action _endCallback;

	private Action _callbackThrowCage;

	private float _delta;

	private NodeMapCameraEffects _nmcE;

	private DialogBoxEffect _dBE;

	private GameObject _cage;

	private PhaseMovement _phase = PhaseMovement.WAIT_D;

	public void Init(Vector3 startPoint, Vector3 endPoint, float timeMovement, Action endCallback, GameObject endFocus, GameObject cage, Action endCallbackThrow)
	{
		_startPointPlayer = startPoint + Vector3.up * 0.5f;
		_endPoint = endPoint;
		_endCallback = endCallback;
		_timeMovement = timeMovement;
		_endFocus = endFocus;
		_callbackThrowCage = endCallbackThrow;
		_nmcE = Camera.main.GetComponent<NodeMapCameraEffects>();
		_nmcE.SetZoom(1f);
		_dBE = (UnityEngine.Object.Instantiate(Resources.Load("DialogNodeMapGUI")) as GameObject).GetComponent<DialogBoxEffect>();
		GameObject gameObject = new GameObject("Panel");
		UIPanel uIPanel = gameObject.AddComponent<UIPanel>();
		uIPanel.depth = 42;
		gameObject.transform.SetParent(endFocus.transform.parent.parent);
		gameObject.transform.localPosition = Vector3.up;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUIScreenShot"));
		_dBE.transform.SetParent(gameObject.transform);
		_dBE.transform.localScale = Vector3.one * 0.6f;
		_startPoint = base.transform.position + Vector3.up;
		base.transform.position = _startPointPlayer;
		_cage = cage;
		_dBE.GetComponent<DialogEffectText>().EnableTopPeack();
		if (GameData.Instance.CurrentCampaignId == GameData.Instance.GetGlobalByKey("episode_funnel_boss_node_map", "episode_2").AsString)
		{
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroGoNodeMapFlora);
		}
	}

	private void UpdateWaitDown()
	{
		_delta += Time.deltaTime;
		if (_delta >= _timeMovement * 0.15f)
		{
			_delta = 0f;
			_phase = PhaseMovement.WAIT_L_BOSS;
			_dBE.transform.position = base.transform.position + Vector3.right * 0.45f - Vector3.up * 0.05f;
			_dBE.InitPosition();
			_dBE.StartEffect(false);
			PlayDefaultButton(0f);
			_dBE.GetComponent<DialogEffectText>().InitEffectKeyText("tid_intro_b_nodemap");
			_startPoint = base.transform.position;
		}
	}

	private void PlayDefaultButton(float delay)
	{
		Action action = delegate
		{
			MasterAudio.PlaySoundAndForget(ButtonSoundOnClick.ButtonSound.UIDefaultButton.ToString());
		};
		if (delay > 0f)
		{
			StartCoroutine(OnPlayDefault(delay, action));
		}
		else
		{
			action();
		}
	}

	private IEnumerator OnPlayDefault(float delay, Action c)
	{
		yield return new WaitForSeconds(delay);
		if (c != null)
		{
			c();
		}
	}

	private void UpdateLeft()
	{
		_delta += Time.deltaTime;
		float num = _timeMovement * 0.3f;
		if (_delta >= num)
		{
			_delta = 0f;
			_phase = PhaseMovement.DOWN_CAGE;
			base.transform.position = Vector3.Lerp(_startPoint, _endPoint + Vector3.up * 0.2f, 1f);
		}
		else
		{
			base.transform.position = Vector3.Lerp(_startPoint, _endPoint + Vector3.up * 0.2f, _delta / num);
			base.transform.position += Mathf.Sin((float)Math.PI * (_delta / (num * 0.5f))) * Vector3.up * 0.1f;
		}
	}

	private void UpdateWSecondMovement()
	{
		_delta += Time.deltaTime;
		float num = _timeMovement * 0.3f / 2f;
		if (_delta >= num)
		{
			_delta = 0f;
			_phase = PhaseMovement.DOWN_CAGE;
			base.transform.position = Vector3.Lerp(_startPoint, _endPoint + Vector3.up * 0.2f, 1f);
			_startPoint = base.transform.position;
		}
		else
		{
			base.transform.position = Vector3.Lerp(_startPoint, _endPoint + Vector3.up * 0.2f, _delta / num);
			base.transform.position += Mathf.Sin((float)Math.PI * (_delta / (num * 0.5f))) * Vector3.up * 0.1f;
		}
	}

	private void UpdateCleanText()
	{
		_delta += Time.deltaTime;
		if (_delta >= _timeMovement * 0.3f)
		{
			_delta = 0f;
			_phase = PhaseMovement.WAIT_L_BOSS;
			PlayDefaultButton(0f);
			_dBE.GetComponent<DialogEffectText>().InitEffectKeyText("tid_intro_b_nodemap_b");
		}
	}

	private void UpdateWaitSecondText()
	{
		_delta += Time.deltaTime;
		if (_delta >= _timeMovement * 0.3f)
		{
			_delta = 0f;
			_phase = PhaseMovement.LEFT_MIDDLE;
			_dBE.StartEffect(true);
		}
	}

	private void UpdateDownCage()
	{
		_delta = 0f;
		_phase = PhaseMovement.WAIT_L;
		_callbackThrowCage();
		_startPoint = _cage.transform.position;
	}

	private void UpdateWaitLeft()
	{
		_delta += Time.deltaTime;
		if (_delta >= _timeMovement * 0.3f * 0.25f)
		{
			_delta = 0f;
			_phase = PhaseMovement.UP;
			_startPoint = base.transform.position;
			_cage.transform.position = Vector3.Lerp(_startPoint, _endPoint - Vector3.up * 0.2f, 1f);
			iTween.ShakePosition(_cage, iTween.Hash("amount", Vector3.up * 0.01f, "time", 0.4f, "islocal", false));
			_endPoint += Vector3.right * 2f;
		}
		else
		{
			float num = Mathf.Clamp(_delta / (_timeMovement * 0.3f * 0.25f), 0f, 1f);
			num *= num;
			_cage.transform.position = Vector3.Lerp(_startPoint, _endPoint - Vector3.up * 0.2f, num);
		}
	}

	private void UpdateUp()
	{
		_delta += Time.deltaTime;
		if (_delta >= _timeMovement * 0.2f)
		{
			_delta = 0f;
			_phase = PhaseMovement.END_FOCUS;
			_startPoint = Camera.main.transform.position;
			_nmcE.SetBoss(null);
			base.transform.position = Vector3.Lerp(_startPoint, _endPoint, 1f);
		}
		else
		{
			base.transform.position = Vector3.Lerp(_startPoint, _endPoint, _delta / (_timeMovement * 0.2f));
		}
	}

	private void UpdateEndFocus()
	{
		_delta += Time.deltaTime;
		if (_delta >= _timeMovement * 0.2f)
		{
			_delta = 0f;
			_phase = PhaseMovement.WAIT_END_FOCUS;
			_dBE.transform.position = _endFocus.transform.position + Vector3.up * 0.2f + Vector3.right * 0.2f;
			_dBE.InitPosition();
			_dBE.StartEffect(false);
			_dBE.GetComponent<DialogEffectText>().EnableBottomPeack();
			PlayDefaultButton(0.25f);
			_dBE.GetComponent<DialogEffectText>().InitEffectKeyText("tid_intro_p_nodemap");
			if (GameData.Instance.CurrentCampaignId == GameData.Instance.GetGlobalByKey("episode_funnel_boss_node_map", "episode_2").AsString)
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroFloraTalks);
			}
		}
		else
		{
			Camera.main.transform.position = Vector3.Lerp(_startPoint, _endFocus.transform.position + Vector3.up, _delta / (_timeMovement * 0.2f));
			_nmcE.LimitsCamera();
		}
	}

	private void WaitEndFocus()
	{
		_delta += Time.deltaTime;
		if (_delta >= _timeMovement * 0.25f)
		{
			_delta = 0f;
			_phase = PhaseMovement.FOCUS_PLAYER;
			_dBE.StartEffect(true);
		}
		Camera.main.transform.position = _endFocus.transform.position + Vector3.up;
		_nmcE.LimitsCamera();
	}

	private void UpdateFocusDragon()
	{
		_delta += Time.deltaTime;
		if (_delta >= _timeMovement * 0.15f)
		{
			_delta = 0f;
			_phase = PhaseMovement.NONE;
			if (_endCallback != null)
			{
				_endCallback();
			}
		}
		Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, _endFocus.transform.position, 1.6f * Time.deltaTime);
		_nmcE.LimitsCamera();
	}

	private void UpdatePhase()
	{
		switch (_phase)
		{
		case PhaseMovement.DOWN:
			break;
		case PhaseMovement.WAIT_D:
			UpdateWaitDown();
			break;
		case PhaseMovement.LEFT_MIDDLE:
			UpdateLeft();
			break;
		case PhaseMovement.LEFT_END:
			UpdateWSecondMovement();
			break;
		case PhaseMovement.WAIT_L:
			UpdateWaitLeft();
			break;
		case PhaseMovement.WAIT_L_SECOND_TEXT:
			UpdateCleanText();
			break;
		case PhaseMovement.WAIT_L_BOSS:
			UpdateWaitSecondText();
			break;
		case PhaseMovement.DOWN_CAGE:
			UpdateDownCage();
			break;
		case PhaseMovement.UP:
			UpdateUp();
			break;
		case PhaseMovement.END_FOCUS:
			UpdateEndFocus();
			break;
		case PhaseMovement.WAIT_END_FOCUS:
			WaitEndFocus();
			break;
		case PhaseMovement.FOCUS_PLAYER:
			UpdateFocusDragon();
			break;
		case PhaseMovement.WAIT_MIDDLE:
			break;
		}
	}

	private void Update()
	{
		UpdatePhase();
	}
}
