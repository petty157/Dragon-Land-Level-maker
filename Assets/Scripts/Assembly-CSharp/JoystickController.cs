using System;
using System.Collections;
using UnityEngine;

public class JoystickController : MonoBehaviour
{
	private const float kMaxTimeFlashCoolDown = 0.5f;

	public TouchController JoysticDynamicIPHONE;

	public TouchController JoysticDynamicIPADMini;

	public TouchController JoysticDynamicIPAD;

	public TouchController JoysticDynamicIPHONEMedium;

	public TouchController JoysticDynamicIPHONESmall;

	public TouchController JoysticStaticIPHONE;

	public TouchController JoysticStaticIPADMini;

	public TouchController JoysticStaticIPAD;

	public UIWidget InterfaceIPHONE;

	public UIWidget InterfaceIPAD;

	public UISprite blackCoolDownIPHONE;

	public UISprite blackCoolDownIPAD;

	public UISprite blackCoolDown;

	public CircleButtonExtended JumpButtonIPAD;

	public CircleButtonExtended FlyButtonIPAD;

	public CircleButtonExtended FireButtonIPAD;

	public UISprite FireBackButtonIPAD;

	public UITexture FireAttackMultiplayerIPAD;

	public CircleButtonExtended JumpButtonIPHONE;

	public CircleButtonExtended FlyButtonIPHONE;

	public CircleButtonExtended FireButtonIPHONE;

	public UISprite FireBackButtonIPHONE;

	public UITexture FireAttackMultiplayerIPHONE;

	public CircleButtonExtended JumpButton;

	public CircleButtonExtended FlyButton;

	public CircleButtonExtended FireButton;

	public UISprite FireBackButton;

	public UITexture FireAttackMultiplayer;

	private bool _previousJumpButtonState;

	private bool _previousFlyButtonState;

	private bool _previousFireButtonState;

	private TouchController _currentJoystick;

	public UITexture ArrowTutorialFireIPAD;

	public UITexture ArrowTutorialFireIPHONE;

	public UITexture ArrowTutorialFlyIPAD;

	public UITexture ArrowTutorialFlyIPHONE;

	public UITexture ArrowTutorialJumpIPAD;

	public UITexture ArrowTutorialJumpIPHONE;

	private string _nameButtonShot;

	private float _deltaTimeCoolDown = -1f;

	private float _coolDownMax;

	private float _deltaTimeCoolDownFlash = -1f;

	public static bool DLAnchored = true;

	public static bool DLLimits;

	public static bool Dynamic = true;

	public static bool DLDisappear;

	private UITexture ArrowTutorialFire;

	private UITexture ArrowTutorialFly;

	private UITexture ArrowTutorialJump;

	private UILabel LabelArrowTutorialJump;

	public TouchStick CurrentStick
	{
		get
		{
			TouchController currentJoystic = GetCurrentJoystic();
			if (currentJoystic == null)
			{
				return null;
			}
			return currentJoystic.GetStick("STICK");
		}
	}

	private void Start()
	{
		if (IGameController.IGCInstance == null)
		{
			Debug.LogException(new Exception("IGameController.IGCInstance is null"), this);
			return;
		}
		IGameController.IGCInstance.JoystickControllerRef = this;
		JoysticDynamicIPHONE.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLFollowFinger = true;
		JoysticDynamicIPHONEMedium.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLFollowFinger = true;
		JoysticDynamicIPHONESmall.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLFollowFinger = true;
		JoysticDynamicIPADMini.GetStick(JoysticDynamicIPADMini.GetStickId("STICK")).DLFollowFinger = true;
		JoysticDynamicIPAD.GetStick(JoysticDynamicIPAD.GetStickId("STICK")).DLFollowFinger = true;
		JoysticDynamicIPHONE.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLAnchored = DLAnchored;
		JoysticDynamicIPHONEMedium.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLAnchored = DLAnchored;
		JoysticDynamicIPHONESmall.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLAnchored = DLAnchored;
		JoysticDynamicIPADMini.GetStick(JoysticDynamicIPADMini.GetStickId("STICK")).DLAnchored = DLAnchored;
		JoysticDynamicIPAD.GetStick(JoysticDynamicIPAD.GetStickId("STICK")).DLAnchored = DLAnchored;
		JoysticDynamicIPHONE.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = true;
		JoysticDynamicIPHONEMedium.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = true;
		JoysticDynamicIPHONESmall.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = true;
		JoysticDynamicIPADMini.GetStick(JoysticDynamicIPADMini.GetStickId("STICK")).DLDisappear = true;
		JoysticDynamicIPAD.GetStick(JoysticDynamicIPAD.GetStickId("STICK")).DLDisappear = true;
		JoysticDynamicIPHONE.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = DLDisappear;
		JoysticDynamicIPHONEMedium.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = DLDisappear;
		JoysticDynamicIPHONESmall.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = DLDisappear;
		JoysticDynamicIPADMini.GetStick(JoysticDynamicIPADMini.GetStickId("STICK")).DLDisappear = DLDisappear;
		JoysticDynamicIPAD.GetStick(JoysticDynamicIPAD.GetStickId("STICK")).DLDisappear = DLDisappear;
		JoysticDynamicIPHONE.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLScreenLimit = DLLimits;
		JoysticDynamicIPHONEMedium.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLScreenLimit = DLLimits;
		JoysticDynamicIPHONESmall.GetStick(JoysticDynamicIPHONE.GetStickId("STICK")).DLScreenLimit = DLLimits;
		JoysticDynamicIPADMini.GetStick(JoysticDynamicIPADMini.GetStickId("STICK")).DLScreenLimit = DLLimits;
		JoysticDynamicIPAD.GetStick(JoysticDynamicIPAD.GetStickId("STICK")).DLScreenLimit = DLLimits;
		JoysticStaticIPHONE.GetStick(JoysticDynamicIPAD.GetStickId("STICK")).DLFollowFinger = false;
		JoysticStaticIPADMini.GetStick(JoysticDynamicIPAD.GetStickId("STICK")).DLFollowFinger = false;
		JoysticStaticIPAD.GetStick(JoysticDynamicIPAD.GetStickId("STICK")).DLFollowFinger = false;
	}

	public void SetPlayer(ProxyPlayer player)
	{
		DeactivateAllJoysticks();
		if (JumpButton != null)
		{
			JumpButton.gameObject.SetActive(true);
		}
		if (FlyButton != null)
		{
			FlyButton.gameObject.SetActive(true);
		}
		if (FireButton != null)
		{
			FireButton.gameObject.SetActive(true);
		}
		if (FireBackButton != null)
		{
			FireBackButton.gameObject.SetActive(true);
		}
		if (FireAttackMultiplayer != null)
		{
			DisableAttackButtonMultiplayer();
		}
		if (ScreenResolution.Instance.IsMobile)
		{
			if (Dynamic)
			{
				JoysticDynamicIPHONEMedium.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = JoysticDynamicIPHONEMedium;
			}
			else
			{
				JoysticStaticIPHONE.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = JoysticStaticIPHONE;
			}
			InterfaceIPHONE.gameObject.SetActive(true);
			JumpButton = JumpButtonIPHONE;
			FlyButton = FlyButtonIPHONE;
			FireButton = FireButtonIPHONE;
			FireBackButton = FireBackButtonIPHONE;
			blackCoolDown = blackCoolDownIPHONE;
			FireAttackMultiplayer = FireAttackMultiplayerIPHONE;
			ArrowTutorialFire = ArrowTutorialFireIPHONE;
			ArrowTutorialFly = ArrowTutorialFlyIPHONE;
			ArrowTutorialJump = ArrowTutorialJumpIPHONE;
		}
		else if (ScreenResolution.Instance.IsTabletMini)
		{
			if (Dynamic)
			{
				JoysticDynamicIPADMini.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = JoysticDynamicIPADMini;
			}
			else
			{
				JoysticStaticIPADMini.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = JoysticStaticIPADMini;
			}
			InterfaceIPAD.gameObject.SetActive(true);
			JumpButton = JumpButtonIPAD;
			FlyButton = FlyButtonIPAD;
			FireButton = FireButtonIPAD;
			FireBackButton = FireBackButtonIPAD;
			blackCoolDown = blackCoolDownIPAD;
			FireAttackMultiplayer = FireAttackMultiplayerIPAD;
			ArrowTutorialFire = ArrowTutorialFireIPAD;
			ArrowTutorialFly = ArrowTutorialFlyIPAD;
			ArrowTutorialJump = ArrowTutorialJumpIPAD;
		}
		else
		{
			if (Dynamic)
			{
				JoysticDynamicIPAD.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = JoysticDynamicIPAD;
			}
			else
			{
				JoysticDynamicIPAD.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = JoysticDynamicIPAD;
			}
			InterfaceIPAD.gameObject.SetActive(true);
			JumpButton = JumpButtonIPAD;
			FlyButton = FlyButtonIPAD;
			FireButton = FireButtonIPAD;
			FireBackButton = FireBackButtonIPAD;
			blackCoolDown = blackCoolDownIPAD;
			FireAttackMultiplayer = FireAttackMultiplayerIPAD;
			ArrowTutorialFire = ArrowTutorialFireIPAD;
			ArrowTutorialFly = ArrowTutorialFlyIPAD;
			ArrowTutorialJump = ArrowTutorialJumpIPAD;
		}
		LabelArrowTutorialJump = ArrowTutorialJump.transform.parent.GetChild(1).GetComponent<UILabel>();
		player.GetDragon().GetInputController()._joystickStickId = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick.GetStickId("STICK");
		_currentJoystick = player.GetDragon().GetInputController()._joystick;
		_currentJoystick.gameObject.SetActive(true);
		if ((bool)GameController.instance)
		{
			LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
			bool flag = levelById != null && levelById.LearnAttack;
			if (!UserState.Instance.AttackLearned && !flag)
			{
				FireButton.gameObject.SetActive(false);
				FireBackButton.gameObject.SetActive(false);
			}
			if (levelById == null || !levelById.LearnGlide)
			{
				FlyButton.gameObject.SetActive(false);
			}
		}
		blackCoolDown.gameObject.SetActive(false);
		FireButton.transform.GetChild(0).GetComponent<UISprite>().alpha = 0f;
		FireButton.Disable();
		UpdateSpecialSkillButton(player);
		AttackButton attackButton = FireButton as AttackButton;
		if ((bool)attackButton)
		{
			attackButton.numUses.Clear();
			if ((bool)NetworkGameController.instance)
			{
				attackButton.numUses.gameObject.SetActive(false);
			}
		}
		CurrentStick.DLScreenLimitX = 0.5f;
		CurrentStick.DLScreenLimitX = 0.5f;
		player.GetDragon().GetInputController().SetJoystick(this);
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			DisableJoystickByPad();
		}
	}

	private void DisableJoystickByPad()
	{
		Camera componentInChildren = base.gameObject.GetComponentInChildren<Camera>();
		if (componentInChildren != null)
		{
			componentInChildren.gameObject.SetActive(false);
		}
		TouchController componentInChildren2 = base.gameObject.transform.parent.GetComponentInChildren<TouchController>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.enabled = false;
		}
	}

	public DragonCharacterController GetPlayer()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
	}

	public void EnableLabelArrow(bool enabled, string text = "")
	{
		if (LabelArrowTutorialJump != null)
		{
			LabelArrowTutorialJump.gameObject.SetActive(enabled);
			if (!string.IsNullOrEmpty(text))
			{
				LabelArrowTutorialJump.SetKey(text);
			}
		}
	}

	public void ShowCheck()
	{
		StartCoroutine(OnDisableTooltip());
	}

	private IEnumerator OnDisableTooltip()
	{
		if (LabelArrowTutorialJump != null)
		{
			LabelArrowTutorialJump.transform.Find("Check").gameObject.SetActive(true);
			yield return new WaitForSeconds(2f);
			LabelArrowTutorialJump.gameObject.SetActive(false);
		}
	}

	private void UnloadStick()
	{
		if (!(JoysticDynamicIPHONE != null) || JoysticDynamicIPHONE.StickCount <= 0)
		{
			return;
		}
		for (int i = 0; i < JoysticDynamicIPHONE.StickCount; i++)
		{
			TouchStick touchStick = JoysticDynamicIPHONE.sticks[i];
			if (touchStick != null)
			{
				Texture2D releasedHatImg = touchStick.releasedHatImg;
				Texture2D releasedBaseImg = touchStick.releasedBaseImg;
				if (releasedHatImg != null)
				{
					Resources.UnloadAsset(releasedHatImg);
				}
				if (releasedBaseImg != null)
				{
					Resources.UnloadAsset(releasedBaseImg);
				}
			}
		}
	}

	private void OnDestroy()
	{
		if (FireBackButton != null && FireBackButton.atlas != null && FireBackButton.atlas.texture != null)
		{
			Resources.UnloadAsset(FireBackButton.atlas.texture);
		}
		UnloadStick();
	}

	private Rect GetJoystickRegionInPixels()
	{
		TouchController currentJoystic = GetCurrentJoystic();
		TouchStick stick = currentJoystic.GetStick("STICK");
		return Rect.MinMaxRect(currentJoystic.GetScreenX(stick.dynamicRegion.xMin), currentJoystic.GetScreenY(stick.dynamicRegion.yMin), currentJoystic.GetScreenX(stick.dynamicRegion.xMax), currentJoystic.GetScreenY(stick.dynamicRegion.yMax));
	}

	public TouchController ActivateDynamicJoystick()
	{
		DeactivateCurrentJoystick(true);
		if (ScreenResolution.Instance.IsMobile)
		{
			JoysticDynamicIPHONE.gameObject.SetActive(true);
			_currentJoystick = JoysticDynamicIPHONE;
		}
		else if (ScreenResolution.Instance.IsTabletMini)
		{
			JoysticDynamicIPADMini.gameObject.SetActive(true);
			_currentJoystick = JoysticDynamicIPADMini;
		}
		else
		{
			JoysticDynamicIPAD.gameObject.SetActive(true);
			_currentJoystick = JoysticDynamicIPAD;
		}
		_previousJumpButtonState = true;
		_previousFlyButtonState = true;
		_previousFireButtonState = true;
		return _currentJoystick;
	}

	public TouchController ActivateStaticJoystick()
	{
		DeactivateCurrentJoystick(true);
		if (ScreenResolution.Instance.IsMobile)
		{
			JoysticStaticIPHONE.gameObject.SetActive(true);
			_currentJoystick = JoysticStaticIPHONE;
		}
		else if (ScreenResolution.Instance.IsTabletMini)
		{
			JoysticStaticIPADMini.gameObject.SetActive(true);
			_currentJoystick = JoysticStaticIPADMini;
		}
		else
		{
			JoysticStaticIPAD.gameObject.SetActive(true);
			_currentJoystick = JoysticStaticIPAD;
		}
		_previousJumpButtonState = true;
		_previousFlyButtonState = true;
		_previousFireButtonState = true;
		return _currentJoystick;
	}

	public void DeactivateAllJoysticks()
	{
		JoysticDynamicIPHONE.gameObject.SetActive(false);
		JoysticDynamicIPADMini.gameObject.SetActive(false);
		JoysticDynamicIPAD.gameObject.SetActive(false);
		JoysticStaticIPHONE.gameObject.SetActive(false);
		JoysticStaticIPADMini.gameObject.SetActive(false);
		JoysticStaticIPAD.gameObject.SetActive(false);
		_previousJumpButtonState = false;
		_previousFlyButtonState = false;
		_previousFireButtonState = false;
		_currentJoystick = null;
	}

	public TouchController GetCurrentJoystic()
	{
		return _currentJoystick;
	}

	public void DeactivateCurrentJoystick(bool onlyJoystick = false)
	{
		if ((bool)_currentJoystick)
		{
			_currentJoystick.gameObject.SetActive(false);
		}
		if ((bool)JumpButton && !onlyJoystick && JumpButton.gameObject.activeSelf)
		{
			_previousJumpButtonState = JumpButton.gameObject.activeSelf;
			JumpButton.gameObject.SetActive(false);
		}
		if ((bool)FlyButton && !onlyJoystick && FlyButton.gameObject.activeSelf)
		{
			_previousFlyButtonState = FlyButton.gameObject.activeSelf;
			FlyButton.gameObject.SetActive(false);
		}
		if ((bool)FireButton && !onlyJoystick && FireButton.gameObject.activeSelf)
		{
			_previousFireButtonState = FireButton.gameObject.activeSelf;
			FireButton.gameObject.SetActive(false);
		}
	}

	public void ForceActivateCurrentJoystick()
	{
		if ((bool)_currentJoystick)
		{
			_currentJoystick.gameObject.SetActive(true);
		}
		if ((bool)JumpButton)
		{
			_previousJumpButtonState = true;
			JumpButton.gameObject.SetActive(_previousJumpButtonState);
		}
		if ((bool)FireButton)
		{
			_previousFireButtonState = true;
			FireButton.gameObject.SetActive(_previousFireButtonState);
		}
		if ((bool)FlyButton)
		{
			_previousFlyButtonState = true;
			FlyButton.gameObject.SetActive(_previousFlyButtonState);
		}
		if ((bool)GameController.instance)
		{
			LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
			bool flag = GameController.instance._itemPickedCounter > 0;
			if (!UserState.Instance.AttackLearned && levelById != null && !levelById.LearnAttack && !flag)
			{
				FireButton.gameObject.SetActive(false);
			}
			if (levelById != null && !levelById.LearnGlide)
			{
				FlyButton.gameObject.SetActive(false);
			}
		}
	}

	public void ActivateCurrentJoystick(bool onlyJoystick = false)
	{
		if ((bool)_currentJoystick)
		{
			_currentJoystick.gameObject.SetActive(true);
		}
		if ((bool)JumpButton && !onlyJoystick)
		{
			JumpButton.gameObject.SetActive(_previousJumpButtonState);
		}
		if ((bool)FireButton && !onlyJoystick)
		{
			FireButton.gameObject.SetActive(_previousFireButtonState);
		}
		if ((bool)FlyButton && !onlyJoystick)
		{
			FlyButton.gameObject.SetActive(_previousFlyButtonState);
		}
		if (!GameController.instance)
		{
			return;
		}
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById == null)
		{
			Debug.LogError("JOYSTICK CONTROLLER : Could not find level data");
			return;
		}
		bool flag = GameController.instance._itemPickedCounter > 0;
		if (!UserState.Instance.AttackLearned && !levelById.LearnAttack && !flag)
		{
			FireButton.gameObject.SetActive(false);
		}
		if (!levelById.LearnGlide)
		{
			FlyButton.gameObject.SetActive(false);
		}
	}

	public void DeactivateJumpButton()
	{
		JumpButton.gameObject.SetActive(false);
	}

	public void ActivateJumpButton()
	{
		JumpButton.gameObject.SetActive(true);
	}

	public bool IsAnyButtonPressed()
	{
		return JumpButton.isPressed() || FireButton.isPressed() || FlyButton.isPressed();
	}

	public void ChangeIPhoneJoystickBig()
	{
		if ((bool)_currentJoystick)
		{
			_currentJoystick.gameObject.SetActive(false);
		}
		JoysticDynamicIPHONE.gameObject.SetActive(true);
		_currentJoystick = JoysticDynamicIPHONE;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = _currentJoystick;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystickStickId = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick.GetStickId("STICK");
	}

	public void ChangeIPhoneJoystickMedium()
	{
		if ((bool)_currentJoystick)
		{
			_currentJoystick.gameObject.SetActive(false);
		}
		JoysticDynamicIPHONEMedium.gameObject.SetActive(true);
		_currentJoystick = JoysticDynamicIPHONEMedium;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = _currentJoystick;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystickStickId = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick.GetStickId("STICK");
	}

	public void ChangeIPhoneJoystickSmall()
	{
		if ((bool)_currentJoystick)
		{
			_currentJoystick.gameObject.SetActive(false);
		}
		JoysticDynamicIPHONESmall.gameObject.SetActive(true);
		_currentJoystick = JoysticDynamicIPHONESmall;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = _currentJoystick;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystickStickId = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick.GetStickId("STICK");
	}

	public int GetJoystickSize()
	{
		if (_currentJoystick == JoysticDynamicIPHONESmall)
		{
			return 1;
		}
		if (_currentJoystick == JoysticDynamicIPHONEMedium)
		{
			return 2;
		}
		if (_currentJoystick == JoysticDynamicIPHONE)
		{
			return 3;
		}
		return 0;
	}

	public void EnableArrowTutorialFire(bool enabled)
	{
		ArrowTutorialFire.gameObject.SetActive(enabled);
		if (enabled)
		{
			ArrowTutorialFire.GetComponent<TutorialArrowToButton>().StartAnimations();
		}
	}

	public void EnableArrowTutorialFly(bool enabled, string text = "")
	{
		ArrowTutorialFly.gameObject.SetActive(enabled);
		if (enabled)
		{
			ArrowTutorialFly.GetComponent<TutorialArrowToButton>().StartAnimations();
			if (!string.IsNullOrEmpty(text))
			{
				ArrowTutorialFlyIPHONE.transform.parent.Find("Label").GetComponent<UILabel>().SetKey(text);
			}
		}
		else
		{
			ArrowTutorialFly.GetComponent<TutorialArrowToButton>().StopHold();
		}
	}

	public void EnableArrowTutorialJump(bool enabled)
	{
		ArrowTutorialJump.gameObject.SetActive(enabled);
		if (enabled)
		{
			ArrowTutorialJump.GetComponent<TutorialArrowToButton>().StartAnimations();
		}
	}

	public void HideAllArrows()
	{
		ArrowTutorialFire.gameObject.SetActive(false);
		ArrowTutorialFly.gameObject.SetActive(false);
		ArrowTutorialJump.gameObject.SetActive(false);
	}

	public void DisableAttackButton()
	{
		if (!(FireButton == null))
		{
			FireButton.GetComponent<UISprite>().spriteName = "ic_snatch";
			FireButton.GetComponent<UISprite>().alpha = 0.25f;
			FireButton.Disable();
			((AttackButton)FireButton).numUses.gameObject.SetActive(false);
			DisableCooldown();
		}
	}

	public void DisableAttackButtonMultiplayer()
	{
		if (!(FireButton == null))
		{
			if (FireAttackMultiplayer != null)
			{
				FireAttackMultiplayer.gameObject.SetActive(false);
			}
			FireBackButton.spriteName = "bt-ingame";
			FireBackButton.color = new Color(1f, 1f, 1f, 1f);
			FireButton.GetComponent<UISprite>().spriteName = "ic_snatch";
			FireButton.GetComponent<UISprite>().alpha = 0.25f;
			FireButton.Disable();
			((AttackButton)FireButton).numUses.gameObject.SetActive(false);
			DisableCooldown();
		}
	}

	public void EnableAttackButton()
	{
		if (FireButton != null)
		{
			FireButton.gameObject.SetActive(true);
			FireButton.Enable();
			((AttackButton)FireButton).numUses.gameObject.SetActive(true);
			FireButton.GetComponent<UISprite>().alpha = 1f;
		}
		if (FireBackButton != null)
		{
			FireBackButton.gameObject.SetActive(true);
		}
	}

	public void EnableAttackButtonMultiplayer(NetworkPowerUp networkPowerUp)
	{
		if (!(FireButton == null))
		{
			FireBackButton.spriteName = "bt-ingame";
			FireBackButton.color = new Color(1f, 46f / 51f, 0f, 1f);
			FireButton.gameObject.SetActive(true);
			FireButton.Enable();
			FireButton.GetComponent<UISprite>().alpha = 1f;
			FireButton.GetComponent<UISprite>().spriteName = string.Empty;
			if (FireAttackMultiplayer != null)
			{
				FireAttackMultiplayer.gameObject.SetActive(true);
			}
			if (networkPowerUp != null)
			{
				SetAttackButtonTextureName(networkPowerUp.GetIconName());
			}
		}
	}

	public void DisableJumpButton()
	{
		if (!(JumpButton == null))
		{
			JumpButton.GetComponent<UISprite>().alpha = 0.25f;
			JumpButton.Disable();
		}
	}

	public void EnableJumpButton()
	{
		if (!(JumpButton == null))
		{
			JumpButton.GetComponent<UISprite>().alpha = 1f;
			JumpButton.Enable();
		}
	}

	public void DisableGlideButton()
	{
		if (!(FlyButton == null))
		{
			FlyButton.GetComponent<UITexture>().alpha = 0.25f;
			FlyButton.Disable();
		}
	}

	public void EnableGlideButton()
	{
		if (!(FlyButton == null))
		{
			FlyButton.GetComponent<UITexture>().alpha = 1f;
			FlyButton.Enable();
		}
	}

	public void EnableCooldown(float coolDown)
	{
		_deltaTimeCoolDown = 0f;
		_coolDownMax = coolDown;
		blackCoolDown.gameObject.SetActive(true);
	}

	public void DisableCooldown()
	{
		blackCoolDown.gameObject.SetActive(false);
		FireButton.GetComponent<UISprite>().fillAmount = 1f;
		FireBackButton.fillAmount = 1f;
		_deltaTimeCoolDownFlash = -1f;
		FireButton.transform.Find("flashCoolDown").GetComponent<UISprite>().alpha = 0f;
		_deltaTimeCoolDown = -1f;
	}

	public void SetAttackButtonSpriteName(string buttonName)
	{
		if (!(FireButton == null))
		{
			UISprite component = FireButton.GetComponent<UISprite>();
			if ((bool)component)
			{
				component.spriteName = buttonName;
			}
		}
	}

	public void SetAttackButtonTextureName(string buttonName)
	{
		if (!(FireButton == null) && FireAttackMultiplayer != null)
		{
			FireAttackMultiplayer.mainTexture = Resources.Load(buttonName) as Texture;
		}
	}

	public void SetJoystickAlwaysVisible()
	{
		CurrentStick.DLDisappear = false;
		CurrentStick.DLFadeOutGradual = true;
	}

	public void SetJoystickNormalState()
	{
		CurrentStick.DLDisappear = true;
		CurrentStick.DLFadeOutGradual = true;
	}

	private void Update()
	{
		if (_deltaTimeCoolDown >= 0f && IGameController.GameTimeScale > 0f)
		{
			_deltaTimeCoolDown += Time.deltaTime;
			FireButton.GetComponent<UISprite>().fillAmount = _deltaTimeCoolDown / _coolDownMax;
			FireBackButton.fillAmount = _deltaTimeCoolDown / _coolDownMax;
			if (_deltaTimeCoolDown > _coolDownMax)
			{
				FireButton.Enable();
				_deltaTimeCoolDown = -1f;
				_deltaTimeCoolDownFlash = 0f;
			}
		}
		if (_deltaTimeCoolDownFlash >= 0f)
		{
			_deltaTimeCoolDownFlash += Time.deltaTime;
			FireButton.transform.Find("flashCoolDown").GetComponent<UISprite>().alpha = 1f - _deltaTimeCoolDownFlash / 0.5f;
			if (_deltaTimeCoolDownFlash >= 0.5f)
			{
				FireButton.transform.Find("flashCoolDown").GetComponent<UISprite>().alpha = 0f;
				_deltaTimeCoolDownFlash = -1f;
			}
		}
		if ((bool)FireButton && FireButton.GetComponent<UISprite>().alpha == 1f && FireButton.IsDisable())
		{
			FireButton.GetComponent<UISprite>().alpha = 0.25f;
		}
		Apk03SettingsRuntime.TickHideTouch(this);
	}

	private void LateUpdate()
	{
		Apk03SettingsRuntime.TickHideTouch(this);
	}

	public void UpdateSpecialSkillButton(ProxyPlayer player)
	{
		FlyButton.GetComponent<UITexture>().mainTexture = Resources.Load("SpecialSkills/" + player.GetDragon().GetSpecialSkillData().IconName) as Texture;
	}
}
