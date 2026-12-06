using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class GUIMultiplayerMessages : MonoBehaviour
{
	private const string kRaceCountdownGoMessage = "tid_race_countdown_go";

	private const string kCountDownSound = "LVLCountDown";

	private const string kCountDownLastSound = "LVLCountDownLast";

	public static GUIMultiplayerMessages instance;

	public UILabel NetworkCounterLabel;

	public UILabel NetworkCounterLabelAux;

	public UILabel NewNetworkCounterFade;

	public UILabel FinishLabel;

	public UILabel WaitingForPlayersLabel;

	public UILabel NetworkSOSMessage;

	public UILabel NetworkSOSTimer;

	public UILabel NetworkSOSMeters;

	public UILabel BadNotificationLabel;

	public UISprite WarningAdviceSprite;

	public UITexture WarningAttackTexture;

	private bool _countingDown;

	private float _startTimeServer;

	private float _startTimeLocal;

	private int _countingDownNumber = 3;

	private readonly List<NetworkAttackObject> _warningAttacks = new List<NetworkAttackObject>();

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		Reset();
	}

	public void Reset()
	{
		_countingDown = false;
		_startTimeServer = 0f;
		_startTimeLocal = 0f;
		_countingDownNumber = 3;
		_warningAttacks.Clear();
	}

	private void Update()
	{
		if (_countingDown && _countingDownNumber >= 0)
		{
			float val = _startTimeServer - (float)PhotonNetwork.time;
			float val2 = _startTimeLocal - Time.realtimeSinceStartup;
			float num = Math.Min(val, val2);
			if (num <= (float)_countingDownNumber)
			{
				StartCoroutine(ShowCountdown(_countingDownNumber));
				_countingDownNumber--;
			}
		}
	}

	public void ShowMutiplayerFinish()
	{
		iTween.Stop(NetworkCounterLabel.gameObject);
		iTween.Stop(NetworkCounterLabelAux.gameObject);
		NetworkCounterLabel.alpha = 0f;
		NetworkCounterLabelAux.alpha = 0f;
		FinishLabel.gameObject.SetActive(true);
		FinishLabel.transform.localScale = Vector3.zero;
		iTween.ScaleTo(FinishLabel.gameObject, iTween.Hash("scale", Vector3.one, "time", 1f));
		WaitingForPlayersLabel.gameObject.SetActive(true);
		WaitingForPlayersLabel.transform.localScale = Vector3.zero;
		iTween.ScaleTo(WaitingForPlayersLabel.gameObject, iTween.Hash("scale", Vector3.one, "time", 1f, "delay", 1f));
	}

	public void ShowMultiplayerStartCountDown(float StartTimeServer, float offsetTimeLocal)
	{
		_startTimeServer = StartTimeServer;
		_startTimeLocal = Time.realtimeSinceStartup + offsetTimeLocal;
		_countingDown = true;
	}

	private IEnumerator ShowCountdown(int n)
	{
		iTween.Stop(NewNetworkCounterFade.gameObject);
		NewNetworkCounterFade.alpha = 1f;
		string text = string.Empty;
		if (n > 0)
		{
			text = n.ToString();
			MasterAudio.PlaySoundAndForget("LVLCountDown");
		}
		else
		{
			text = ServiceLocator.Instance.LocalizationManager.GetWord("tid_race_countdown_go");
			MasterAudio.PlaySoundAndForget("LVLCountDownLast");
		}
		NewNetworkCounterFade.SetText(text);
		NewNetworkCounterFade.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.5f);
		TweenAlpha ta = TweenAlpha.Begin(NewNetworkCounterFade.gameObject, 0.3f, 0f);
		ta.from = 1f;
	}

	public void SetSOSMessageActive(bool active)
	{
		NetworkSOSMessage.gameObject.SetActive(active);
		NetworkSOSTimer.gameObject.SetActive(active);
		NetworkSOSMeters.gameObject.SetActive(active);
	}

	public void ShowBadNotification(string message)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(BadNotificationLabel.gameObject, BadNotificationLabel.transform.position, BadNotificationLabel.transform.rotation) as GameObject;
		gameObject.transform.parent = BadNotificationLabel.transform.parent;
		gameObject.transform.localScale = BadNotificationLabel.transform.localScale;
		gameObject.GetComponent<UILabel>().SetKey(message);
		gameObject.SetActive(true);
		TweenPosition.Begin(gameObject, 1.5f, gameObject.transform.localPosition + Vector3.up * 100f);
		StartCoroutine(FadeOutAndDestroy(gameObject, 1f, 0.5f));
	}

	private IEnumerator FadeOutAndDestroy(GameObject go, float waitTime, float fadeTime)
	{
		yield return new WaitForSeconds(waitTime);
		TweenAlpha ta = TweenAlpha.Begin(go, fadeTime, 0f);
		ta.from = 1f;
		UnityEngine.Object.Destroy(go, fadeTime + 0.2f);
	}

	public void ShowAttackWarning(NetworkAttackObject missile)
	{
		_warningAttacks.Add(missile);
		if (!WarningAdviceSprite.gameObject.activeSelf)
		{
			WarningAdviceSprite.gameObject.SetActive(true);
			WarningAttackTexture.mainTexture = Resources.Load(missile.GetIconName()) as Texture;
			TweenAlpha tweenAlpha = TweenAlpha.Begin(WarningAdviceSprite.gameObject, 0.3f, 0.5f);
			tweenAlpha.from = 1f;
			tweenAlpha.style = UITweener.Style.PingPong;
		}
	}

	public void HideAttackWarning(NetworkAttackObject missile)
	{
		_warningAttacks.Remove(missile);
		if (_warningAttacks.Count == 0)
		{
			iTween.Stop(WarningAdviceSprite.gameObject);
			WarningAdviceSprite.gameObject.SetActive(false);
		}
		else
		{
			WarningAttackTexture.mainTexture = Resources.Load(_warningAttacks[0].GetIconName()) as Texture;
		}
	}
}
