using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class GUIManager : MonoBehaviour
{
	private const float kCounterAnimationTime = 0.5f;

	private const string kRaceCountdownGoMessage = "tid_race_countdown_go";

	private const string kCountDownSound = "LVLCountDown";

	private const string kCountDownLastSound = "LVLCountDownLast";

	public static GUIManager instance;

	public UILabel ComboLabel;

	public UILabel CounterLabel;

	public UILabel CounterLabelAux;

	public UILabel NewCounterFade;

	public UIWidget containerAppearCollectedGem;

	public UILabel DefaultMessageLabel;

	private Vector3 _counterPosDown;

	private Vector3 _counterPosMiddle;

	private Vector3 _counterPosUp;

	private bool _countingDown;

	private float _startTimeServer;

	private float _startTimeLocal;

	private int _countingDownNumber = 3;

	[HideInInspector]
	public Action CountdownFinishAction;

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
		CountdownFinishAction = null;
		ComboLabel.gameObject.SetActive(false);
		CounterLabel.gameObject.SetActive(false);
		CounterLabelAux.gameObject.SetActive(false);
		NewCounterFade.gameObject.SetActive(false);
		if (DefaultMessageLabel != null)
		{
			ForceDisableInfoMessage();
			DefaultMessageLabel.color = new Color(1f, 1f, 1f, 0f);
		}
		_counterPosDown = new Vector3(0f, -200f, 0f);
		_counterPosMiddle = Vector3.zero;
		_counterPosUp = _counterPosMiddle + (_counterPosMiddle - _counterPosDown);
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

	public void ShowCombo(int hits)
	{
		ComboLabel.SetKey("tid_combo", false, hits.ToString());
		StartCoroutine(AppearAndDisappear(ComboLabel.gameObject));
	}

	private IEnumerator AppearAndDisappear(GameObject go)
	{
		go.transform.localScale = Vector3.zero;
		go.SetActive(true);
		iTween.ScaleTo(go, Vector3.one, 0.5f);
		yield return new WaitForSeconds(1f);
		iTween.ScaleTo(go, Vector3.zero, 0.5f);
		yield return new WaitForSeconds(0.5f);
		go.SetActive(false);
	}

	public void HideRaceWithColors()
	{
		CounterLabel.gameObject.SetActive(false);
		CounterLabelAux.gameObject.SetActive(false);
	}

	public void ShowInfoMessage(bool enabled, string text, Color c)
	{
		DefaultMessageLabel.SetKey(text);
		DefaultMessageLabel.color = c;
		AlphaAnimation alphaAnimation = DefaultMessageLabel.gameObject.AddComponent<AlphaAnimation>();
		alphaAnimation.isReverse = !enabled;
		DefaultMessageLabel.gameObject.SetActive(enabled);
	}

	public void ForceDisableInfoMessage()
	{
		DefaultMessageLabel.gameObject.SetActive(false);
		DefaultMessageLabel.Clear();
		AlphaAnimation component = DefaultMessageLabel.gameObject.GetComponent<AlphaAnimation>();
		if ((bool)component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	public void ShowRaceStartCountDownWithColors()
	{
		CounterLabel.gameObject.SetActive(true);
		CounterLabelAux.gameObject.SetActive(true);
		CounterLabel.alpha = 0f;
		CounterLabelAux.alpha = 0f;
		CounterLabelAux.SetText("3");
		CounterLabelAux.color = Color.red;
		CounterLabelAux.transform.localPosition = _counterPosDown;
		TweenPosition tweenPosition = TweenPosition.Begin(CounterLabelAux.gameObject, 0.5f, _counterPosMiddle);
		tweenPosition.method = UITweener.Method.EaseOut;
		TweenAlpha tweenAlpha = TweenAlpha.Begin(CounterLabelAux.gameObject, 0.5f, 1f);
		tweenAlpha.method = UITweener.Method.EaseOut;
		MasterAudio.PlaySoundAndForget("LVLCountDown");
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_race_countdown_go");
		StartCoroutine(CountDownToWithColors(2, word));
	}

	private IEnumerator CountDownToWithColors(int secondsLeft, string zeroText)
	{
		yield return new WaitForSeconds(1f);
		UILabel aux = CounterLabel;
		CounterLabel = CounterLabelAux;
		CounterLabelAux = aux;
		CounterLabelAux.alpha = 0f;
		CounterLabelAux.transform.localPosition = _counterPosDown;
		if (secondsLeft > 0)
		{
			if (secondsLeft <= 1)
			{
				CounterLabelAux.color = Color.yellow;
			}
			else
			{
				CounterLabelAux.color = Color.red;
			}
			CounterLabelAux.SetText(secondsLeft.ToString());
			MasterAudio.PlaySoundAndForget("LVLCountDown");
		}
		else
		{
			CounterLabelAux.color = Color.green;
			CounterLabelAux.SetText(zeroText);
			MasterAudio.PlaySoundAndForget("LVLCountDownLast");
		}
		TweenPosition tweenPositionUp = TweenPosition.Begin(CounterLabel.gameObject, 0.5f, _counterPosUp);
		tweenPositionUp.method = UITweener.Method.EaseOut;
		TweenAlpha tweenAlphaUp = TweenAlpha.Begin(CounterLabel.gameObject, 0.5f, 0f);
		tweenAlphaUp.method = UITweener.Method.EaseOut;
		TweenPosition tweenPositionMiddle = TweenPosition.Begin(CounterLabelAux.gameObject, 0.5f, _counterPosMiddle);
		tweenPositionMiddle.method = UITweener.Method.EaseOut;
		TweenAlpha tweenAlphaMiddle = TweenAlpha.Begin(CounterLabelAux.gameObject, 0.5f, 1f);
		tweenAlphaMiddle.method = UITweener.Method.EaseOut;
		if (secondsLeft > 0)
		{
			StartCoroutine(CountDownToWithColors(secondsLeft - 1, zeroText));
			yield break;
		}
		if (CountdownFinishAction != null)
		{
			CountdownFinishAction();
		}
		yield return new WaitForSeconds(0.5f);
		TweenAlpha tweenAlphaGO = TweenAlpha.Begin(CounterLabelAux.gameObject, 0.5f, 0f);
		tweenAlphaGO.method = UITweener.Method.EaseOut;
	}

	private IEnumerator ShowCountdown(int n)
	{
		iTween.Stop(NewCounterFade.gameObject);
		NewCounterFade.alpha = 1f;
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
		NewCounterFade.SetText(text);
		NewCounterFade.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.5f);
		TweenAlpha ta = TweenAlpha.Begin(NewCounterFade.gameObject, 0.3f, 0f);
		ta.from = 1f;
	}
}
