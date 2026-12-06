using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Utils;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor
{
	public static UIButton current;

	public bool dragHighlight;

	public string hoverSprite;

	public string pressedSprite;

	public string disabledSprite;

	public Sprite hoverSprite2D;

	public Sprite pressedSprite2D;

	public Sprite disabledSprite2D;

	public bool pixelSnap;

	public List<EventDelegate> onClick = new List<EventDelegate>();

	public List<EventDelegate> onWaitClick = new List<EventDelegate>();

	protected float waitTime = 0.2f;

	public List<EventDelegate> onPress = new List<EventDelegate>();

	public List<EventDelegate> onWaitPress = new List<EventDelegate>();

	public bool OnClickLockBackbutton;

	public bool OnPressLockBackbutton = true;

	[NonSerialized]
	private UISprite mSprite;

	[NonSerialized]
	private UI2DSprite mSprite2D;

	[NonSerialized]
	private string mNormalSprite;

	[NonSerialized]
	private Coroutine _waitPressCoroutine;

	[NonSerialized]
	private Sprite mNormalSprite2D;

	private bool isPressed;

	public override bool isEnabled
	{
		get
		{
			if (!base.enabled)
			{
				return false;
			}
			Collider component = base.gameObject.GetComponent<Collider>();
			if ((bool)component && component.enabled)
			{
				return true;
			}
			Collider2D component2 = GetComponent<Collider2D>();
			return (bool)component2 && component2.enabled;
		}
		set
		{
			if (isEnabled == value)
			{
				return;
			}
			Collider component = base.gameObject.GetComponent<Collider>();
			if (component != null)
			{
				component.enabled = value;
				UIButton[] components = GetComponents<UIButton>();
				UIButton[] array = components;
				foreach (UIButton uIButton in array)
				{
					uIButton.SetState((!value) ? State.Disabled : State.Normal, false);
				}
				return;
			}
			Collider2D component2 = GetComponent<Collider2D>();
			if (component2 != null)
			{
				component2.enabled = value;
				UIButton[] components2 = GetComponents<UIButton>();
				UIButton[] array2 = components2;
				foreach (UIButton uIButton2 in array2)
				{
					uIButton2.SetState((!value) ? State.Disabled : State.Normal, false);
				}
			}
			else
			{
				base.enabled = value;
			}
		}
	}

	public string normalSprite
	{
		get
		{
			if (!mInitDone)
			{
				OnInit();
			}
			return mNormalSprite;
		}
		set
		{
			if (!mInitDone)
			{
				OnInit();
			}
			if (mSprite != null && !string.IsNullOrEmpty(mNormalSprite) && mNormalSprite == mSprite.spriteName)
			{
				mNormalSprite = value;
				SetSprite(value);
				NGUITools.SetDirty(mSprite);
				return;
			}
			mNormalSprite = value;
			if (mState == State.Normal)
			{
				SetSprite(value);
			}
		}
	}

	public Sprite normalSprite2D
	{
		get
		{
			if (!mInitDone)
			{
				OnInit();
			}
			return mNormalSprite2D;
		}
		set
		{
			if (!mInitDone)
			{
				OnInit();
			}
			if (mSprite2D != null && mNormalSprite2D == mSprite2D.sprite2D)
			{
				mNormalSprite2D = value;
				SetSprite(value);
				NGUITools.SetDirty(mSprite);
				return;
			}
			mNormalSprite2D = value;
			if (mState == State.Normal)
			{
				SetSprite(value);
			}
		}
	}

	protected override void OnDisable()
	{
		current = null;
		base.OnDisable();
	}

	protected override void OnInit()
	{
		base.OnInit();
		mSprite = mWidget as UISprite;
		mSprite2D = mWidget as UI2DSprite;
		if (mSprite != null)
		{
			mNormalSprite = mSprite.spriteName;
		}
		if (mSprite2D != null)
		{
			mNormalSprite2D = mSprite2D.sprite2D;
		}
	}

	protected override void OnEnable()
	{
		if (isEnabled)
		{
			if (mInitDone)
			{
				OnHover(UICamera.hoveredObject == base.gameObject);
			}
		}
		else
		{
			SetState(State.Disabled, true);
		}
	}

	protected override void OnDragOver()
	{
		if (isEnabled && (dragHighlight || UICamera.currentTouch.pressed == base.gameObject))
		{
			base.OnDragOver();
		}
	}

	protected override void OnDragOut()
	{
		if (isEnabled && (dragHighlight || UICamera.currentTouch.pressed == base.gameObject))
		{
			base.OnDragOut();
		}
	}

	protected virtual void OnClick()
	{
		// Destroyed UIButton after ClosePopup while UICamera.ProcessRelease still notifies OnClick.
		if (this == null || !isEnabled)
		{
			if (current == this)
			{
				current = null;
			}
			return;
		}
		// Another button owns the static lock — ignore.
		if (current != null && current != this)
		{
			return;
		}
		// Press-wait owns this button. Prefer immediate onClick when present and
		// cancel pending onWaitPress so the same handler is not invoked twice.
		// Wish/Claim wire only onWaitPress — do not dual-fire onClick+onWaitPress.
		if (current == this)
		{
			if (onClick.Count > 0)
			{
				CancelWaitPress();
				if (OnClickLockBackbutton)
				{
					NGUIButtonController.LockAndroidBackButton(true);
				}
				EventDelegate.Execute(onClick);
				current = null;
				isPressed = false;
				return;
			}
			// onClick empty: leave WaitAndExecute running. If it was cancelled, fire once.
			if (onWaitPress.Count > 0 && _waitPressCoroutine == null)
			{
				if (OnClickLockBackbutton)
				{
					NGUIButtonController.LockAndroidBackButton(true);
				}
				EventDelegate.Execute(onWaitPress);
				current = null;
				isPressed = false;
			}
			return;
		}
		current = this;
		if (OnClickLockBackbutton)
		{
			NGUIButtonController.LockAndroidBackButton(true);
		}
		if (onClick.Count > 0)
		{
			EventDelegate.Execute(onClick);
			if (this == null)
			{
				current = null;
				return;
			}
			if (onWaitClick.Count > 0)
			{
				if (gameObject != null && gameObject.activeInHierarchy)
				{
					StartCoroutine(WaitAndExecuteClick());
				}
				else
				{
					EventDelegate.Execute(onWaitClick);
					current = null;
				}
			}
			else
			{
				current = null;
			}
		}
		else if (onWaitPress.Count > 0)
		{
			// Authentic Wish/Claim wire only onWaitPress; PC may deliver click without a press-wait.
			EventDelegate.Execute(onWaitPress);
			current = null;
		}
		else
		{
			current = null;
		}
	}

	private IEnumerator WaitAndExecuteClick()
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(waitTime));
		EventDelegate.Execute(onWaitClick);
		current = null;
	}

	protected override void OnPress(bool pressed)
	{
		base.OnPress(pressed);
		if (onPress.Count == 0)
		{
			return;
		}
		if (current == null && isEnabled && !isPressed && pressed)
		{
			isPressed = true;
			current = this;
			if (OnPressLockBackbutton)
			{
				NGUIButtonController.LockAndroidBackButton(true);
			}
			EventDelegate.Execute(onPress);
			CancelWaitPress();
			_waitPressCoroutine = StartCoroutine(WaitAndExecute());
		}
		else if (isPressed && !pressed)
		{
			isPressed = false;
		}
	}

	private void CancelWaitPress()
	{
		if (_waitPressCoroutine != null)
		{
			StopCoroutine(_waitPressCoroutine);
			_waitPressCoroutine = null;
		}
	}

	private IEnumerator WaitAndExecute()
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(waitTime));
		_waitPressCoroutine = null;
		EventDelegate.Execute(onWaitPress);
		current = null;
	}

	public void OnClickGamePad()
	{
		OnClick();
	}

	public void OnPressGamePad()
	{
		OnPressGamePad(true);
	}

	private void OnPressGamePad(bool pressed)
	{
		base.OnPress(pressed);
		if (onPress.Count != 0)
		{
			if (current == null && pressed)
			{
				isPressed = true;
				current = this;
				EventDelegate.Execute(onPress);
				CancelWaitPress();
				_waitPressCoroutine = StartCoroutine(WaitAndExecute());
			}
			else if (isPressed && !pressed)
			{
				isPressed = false;
			}
		}
	}

	public override void SetState(State state, bool immediate)
	{
		base.SetState(state, immediate);
		if (mSprite != null)
		{
			switch (state)
			{
			case State.Normal:
				SetSprite(mNormalSprite);
				break;
			case State.Hover:
				SetSprite((!string.IsNullOrEmpty(hoverSprite)) ? hoverSprite : mNormalSprite);
				break;
			case State.Pressed:
				SetSprite(pressedSprite);
				break;
			case State.Disabled:
				SetSprite(disabledSprite);
				break;
			}
		}
		else if (mSprite2D != null)
		{
			switch (state)
			{
			case State.Normal:
				SetSprite(mNormalSprite2D);
				break;
			case State.Hover:
				SetSprite((!(hoverSprite2D == null)) ? hoverSprite2D : mNormalSprite2D);
				break;
			case State.Pressed:
				SetSprite(pressedSprite2D);
				break;
			case State.Disabled:
				SetSprite(disabledSprite2D);
				break;
			}
		}
	}

	protected void SetSprite(string sp)
	{
		if (mSprite != null && !string.IsNullOrEmpty(sp) && mSprite.spriteName != sp)
		{
			mSprite.spriteName = sp;
			if (pixelSnap)
			{
				mSprite.MakePixelPerfect();
			}
		}
	}

	protected void SetSprite(Sprite sp)
	{
		if (sp != null && mSprite2D != null && mSprite2D.sprite2D != sp)
		{
			mSprite2D.sprite2D = sp;
			if (pixelSnap)
			{
				mSprite2D.MakePixelPerfect();
			}
		}
	}
}
