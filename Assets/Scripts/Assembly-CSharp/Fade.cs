using System.Collections.Generic;
using UnityEngine;

public class Fade : MonoBehaviour
{
	private enum PhaseFade
	{
		NONE = -1,
		UP = 0,
		WAITING = 1,
		FADEOUT = 2
	}

	private delegate void PhaseF();

	public bool isFadeOut = true;

	public float TimeWait = 0.5f;

	public float TimeFade = 0.5f;

	public float TimeBeforeFade = 1f;

	private float _deltaTime;

	private float _alpha;

	private UIWidget widget;

	private PhaseFade _currentFadePhase = PhaseFade.NONE;

	private Dictionary<PhaseFade, PhaseF> _phases = new Dictionary<PhaseFade, PhaseF>();

	private void Start()
	{
		widget = base.transform.GetComponent<UIWidget>();
		_alpha = widget.alpha;
		_currentFadePhase = PhaseFade.UP;
		_phases.Add(PhaseFade.UP, PhaseUp);
		_phases.Add(PhaseFade.WAITING, PhaseWait);
		_phases.Add(PhaseFade.FADEOUT, PhaseFadeOut);
	}

	private void PhaseUp()
	{
		if (_deltaTime >= TimeBeforeFade)
		{
			_deltaTime = 0f;
			_currentFadePhase = PhaseFade.WAITING;
		}
		else
		{
			Vector3 localPosition = base.transform.localPosition;
			localPosition.y += Time.deltaTime * 0.5f;
			base.transform.localPosition = localPosition;
		}
	}

	private void PhaseWait()
	{
		if (_deltaTime >= TimeWait)
		{
			_deltaTime = 0f;
			_currentFadePhase = PhaseFade.FADEOUT;
		}
	}

	private void PhaseFadeOut()
	{
		if (_deltaTime >= TimeFade)
		{
			widget.gameObject.SetActive(false);
			widget.alpha = 0f;
			Object.Destroy(this);
		}
		else if (isFadeOut)
		{
			widget.alpha = Mathf.Lerp(_alpha, 0f, _deltaTime / TimeFade);
		}
		else
		{
			widget.alpha = Mathf.Lerp(_alpha, 1f, _deltaTime / TimeFade);
		}
	}

	private void Update()
	{
		_deltaTime += Time.deltaTime;
		_phases[_currentFadePhase]();
	}
}
