using System;
using UnityEngine;

public class KinematicIntroduction : MonoBehaviour
{
	private const int kMaxTaps = 2;

	private const float kTimeFade = 0.6f;

	private const float kTimeFlash = 0.5f;

	public UIWidget topKinematic;

	public UIWidget bottomKinematic;

	public UISprite background;

	public UISprite backgroundDialog;

	public Camera FirstCamera;

	public Camera SecondCamera;

	public bool StartBackground = true;

	public Action _callbackFade;

	public UILabel skipLabel;

	[HideInInspector]
	public bool CanSkip;

	private float _delta;

	private bool _isFading;

	private bool _fadeIn = true;

	private bool _isFlash;

	private int _numFlashes = 2;

	private int _currentFlashes;

	private int _numTaps;

	private void Awake()
	{
		if (StartBackground)
		{
			background.alpha = 1f;
		}
		skipLabel.alpha = 0f;
	}

	public void EnableKinematic(bool changeParent = false)
	{
		Vector3 vector = Vector3.up * topKinematic.height;
		iTween.MoveTo(topKinematic.gameObject, iTween.Hash("position", -vector, "islocal", true, "time", 0.5f));
		iTween.MoveTo(bottomKinematic.gameObject, iTween.Hash("position", vector, "islocal", true, "time", 0.5f));
		backgroundDialog.alpha = 0.5f;
		if (changeParent)
		{
			GameObject gameObject = new GameObject("DialogPanel");
			gameObject.AddComponent<UIPanel>();
			gameObject.transform.SetParent(topKinematic.transform.parent.parent);
			topKinematic.transform.parent.SetParent(gameObject.transform);
			bottomKinematic.transform.parent.SetParent(gameObject.transform);
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel9"));
		}
	}

	public void DisableKinematic(bool changeParent = false)
	{
		backgroundDialog.alpha = 0f;
		iTween.MoveTo(topKinematic.gameObject, iTween.Hash("position", Vector3.zero, "islocal", true, "time", 0.5f));
		iTween.MoveTo(bottomKinematic.gameObject, iTween.Hash("position", Vector3.zero, "islocal", true, "time", 0.5f));
		if (changeParent)
		{
			Transform parent = topKinematic.transform.parent.parent;
			if (parent.name.Contains("Dialog"))
			{
				topKinematic.transform.parent.SetParent(parent.transform.parent);
				bottomKinematic.transform.parent.SetParent(parent.transform.parent);
				UnityEngine.Object.Destroy(parent.gameObject);
			}
		}
	}

	public void Fade(bool fade)
	{
		background.spriteName = "backgroundText";
		_fadeIn = fade;
		_delta = 0f;
		_isFading = true;
	}

	public void Flash()
	{
		background.spriteName = "backgroundWhite";
		_delta = 0f;
		_isFlash = true;
	}

	private void CheckTouchSkip()
	{
		if (Input.GetMouseButtonUp(0))
		{
			Skip();
		}
	}

	private void CheckTouchMobile()
	{
		if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
		{
			Skip();
		}
	}

	public void Skip()
	{
		if (CanSkip)
		{
			_numTaps++;
			if (_numTaps >= 2)
			{
				ServiceLocator.Instance.LoadInitScreen();
				CanSkip = false;
			}
		}
	}

	private void UpdateFade()
	{
		_delta += Time.deltaTime;
		if (_delta > 0.6f)
		{
			_isFading = false;
			if (_fadeIn)
			{
				background.alpha = 0f;
			}
			else
			{
				background.alpha = 1f;
			}
			if (_callbackFade != null)
			{
				_callbackFade();
				_callbackFade = null;
			}
		}
		else
		{
			background.alpha = Mathf.Lerp(0f, 1f, (!_fadeIn) ? (_delta / 0.6f) : (1f - _delta / 0.6f));
		}
	}

	private void UpdateFlash()
	{
		_delta += Time.deltaTime;
		if (_delta > 0.5f)
		{
			_currentFlashes++;
			if (_currentFlashes < _numFlashes)
			{
				background.alpha = 1f;
				_delta = 0f;
			}
			else
			{
				_isFlash = false;
			}
		}
		else
		{
			background.alpha = Mathf.Lerp(1f, 0f, _delta / 0.5f);
		}
	}

	private void Update()
	{
		CheckTouchMobile();
		if (_isFading || _isFlash)
		{
			if (_isFading)
			{
				UpdateFade();
			}
			else if (_isFlash)
			{
				UpdateFlash();
			}
		}
	}
}
