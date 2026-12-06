using System;
using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

public class TutorialScreen : MonoBehaviour
{
	private const float kScaleArrow = 0.8f;

	private const float kTimeMovementArrow = 0.45f;

	private const float kDelayMovementArrow = 0f;

	public UISprite BackgroundSprite;

	public UIWidget BackgroundWidget;

	public UIWidget TextMentorContainer;

	public UITexture mentorTexture;

	public UITexture backgroundMentorSprite;

	public UITexture Arrow;

	public UILabel LabelSkip;

	public UILabel LabelMentor;

	public TutorialScreenPositionMentor TutorialScreenPosition;

	private Transform _widgetToChangeLayer;

	private Transform _widgetToPoint;

	private Transform _widgetPrevious;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _endPosition = Vector3.zero;

	private Vector3 _scaleEndArrow = Vector3.one;

	private int _layer = -1;

	public GameObject cameraTutorial;

	private TutorialStepData _step;

	private bool _addedPanel;

	private bool _canPressWidget = true;

	private bool _loadSkipScreen;

	private Coroutine _coroutineParticle;

	public void ReloadInfoScene(TutorialStepData step, bool hideLabelSkip, string textMentor, string nameElementToPoint, bool hasCreateInstance, float scaleFactor, bool forceDisappearElement, GameObject objectToPoint = null)
	{
		_step = step;
		ReloadInfo(step, hideLabelSkip, textMentor, hasCreateInstance, scaleFactor, forceDisappearElement, nameElementToPoint, objectToPoint);
	}

	private void Awake()
	{
		EnableTextures();
	}

	private void Start()
	{
		EnabledCamera(false);
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, TapSkip);
	}

	private void EnableTextures()
	{
		mentorTexture.mainTexture = Resources.Load("mentor_dragon") as Texture;
		if (Arrow.mainTexture == null)
		{
			Arrow.mainTexture = Resources.Load("gr-arrow-tutorial") as Texture;
		}
		backgroundMentorSprite.mainTexture = Resources.Load("bg_mentor") as Texture;
	}

	private void DisableTextures()
	{
		if (mentorTexture.mainTexture != null)
		{
			Resources.UnloadAsset(mentorTexture.mainTexture);
			mentorTexture.mainTexture = null;
		}
		if (backgroundMentorSprite.mainTexture != null)
		{
			Resources.UnloadAsset(backgroundMentorSprite.mainTexture);
			backgroundMentorSprite.mainTexture = null;
		}
	}

	private void ReloadInfo(TutorialStepData step, bool hideLabelSkip, string textMentor, bool hasCreateInstance, float scaleFactor, bool forceDisappearElement, string nameElementToPoint, GameObject objectToPoint = null)
	{
		UIRoot root = GetRoot(base.transform);
		Vector3 endPositionArrow = (Vector3.right * root.manualWidth + root.manualHeight * Vector3.up) * 5E-05f;
		Vector3 eulerAngles = Arrow.transform.rotation.eulerAngles;
		eulerAngles.z = step.RotationAngle;
		Arrow.transform.rotation = Quaternion.Euler(eulerAngles);
		Arrow.gameObject.SetActive(hideLabelSkip);
		_loadSkipScreen = !hideLabelSkip;
		if (hideLabelSkip)
		{
			OnPositionArrow(nameElementToPoint, step.PositionArrow, endPositionArrow, step.RotationAngle, hasCreateInstance, scaleFactor, forceDisappearElement, objectToPoint);
		}
		else
		{
			_canPressWidget = false;
			ProxyPadController.Instance.PadNavigation.DisableFocus();
			ProxyPadController.Instance.PadNavigation.LockPress();
			ProxyPadController.Instance.PadNavigation.LockMovement();
			StartCoroutine(EnableButton());
		}
		LabelMentor.SetText(textMentor);
		if (TutorialScreenPosition.gameObject.activeSelf)
		{
			TutorialScreenPosition.ReloadPositions(step);
		}
	}

	public UIRoot GetRoot(Transform t)
	{
		UIRoot component = t.GetComponent<UIRoot>();
		return (!component) ? GetRoot(t.parent) : component;
	}

	public void HideMentor()
	{
		mentorTexture.gameObject.SetActive(false);
		backgroundMentorSprite.enabled = false;
	}

	public void HideScreenMentor()
	{
		BackgroundWidget.gameObject.SetActive(false);
		Arrow.gameObject.SetActive(false);
		backgroundMentorSprite.gameObject.SetActive(false);
		Collider component = _widgetToPoint.GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = false;
		}
		Collider[] componentsInChildren = _widgetToPoint.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
	}

	public Transform GetWidgetToPoint()
	{
		return _widgetToPoint;
	}

	public void TapToSkip()
	{
		if (_canPressWidget)
		{
			TutorialManager.Instance.ThrowEvent();
		}
	}

	private static float DegToRad(float degrees)
	{
		return (float)Math.PI * degrees / 180f;
	}

	public void ChangeLayerObject(ContainerStorageItem cSI)
	{
		StartCoroutine(OnChangeLayer(cSI));
	}

	public void ChangesInContainer(TutorialStepData step, bool enabled)
	{
		switch (step.TypeTutorial)
		{
		case TutorialManager.Tutorials.BOOSTER_ATTACK:
			ApplyChangesBoosterAttack(enabled);
			break;
		case TutorialManager.Tutorials.DRAGON_BUY:
			break;
		case TutorialManager.Tutorials.FIRST_SESSION:
		case TutorialManager.Tutorials.FAST_TRACK:
			ApplyChangesFirstSession(enabled);
			break;
		case TutorialManager.Tutorials.DRAGON_UPGRADE:
		case TutorialManager.Tutorials.POTION_EXPERIENCE:
		case TutorialManager.Tutorials.CHANGE_EPISODE:
		case TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH:
		case TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE:
		case TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND:
		case TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE_SECOND:
		case TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE:
			ApplyChangesInScrollView(enabled);
			break;
		case TutorialManager.Tutorials.BOOSTER_STORAGE:
			if (step.NameClass == "TutorialStepUseBoosterStorage")
			{
				TutorialScreenPosition.gameObject.SetActive(false);
			}
			break;
		case TutorialManager.Tutorials.BOOSTER_CHEST:
		case TutorialManager.Tutorials.GATCHA:
		case TutorialManager.Tutorials.PLAY_NODE_MAP:
		case TutorialManager.Tutorials.UNLOCK_GRINDING_NODE:
		case TutorialManager.Tutorials.RECOMMENDED_LIFE:
		case TutorialManager.Tutorials.FAST_TRACK_INGAME:
		case TutorialManager.Tutorials.EVOLVE:
			break;
		}
	}

	public void ForcePositionTextInWidget()
	{
		Vector3 position = TextMentorContainer.transform.position;
		UIRoot root = GetRoot(base.transform);
		if (!(root == null) && !(_widgetToPoint == null))
		{
			position.x = _widgetToPoint.transform.position.x;
			position.x += 0.001f * (float)root.manualWidth;
			TextMentorContainer.transform.position = position;
		}
	}

	private void ApplyChangesDailyGoals(bool enabled)
	{
		Vector3 worldCoordinatesInDifferentsCameras = PrototypeHelper.GetWorldCoordinatesInDifferentsCameras(NodemapScenesController.Instance.NodeMapGUI.cameraObj.GetComponent<Camera>(), cameraTutorial.GetComponent<Camera>(), _widgetPrevious.transform.position);
		_widgetToPoint.transform.position = worldCoordinatesInDifferentsCameras;
		_widgetToPoint.transform.localPosition = _widgetToPoint.transform.localPosition - 164f * Vector3.forward;
		float num = 1f;
		_widgetToPoint.transform.localScale = Vector3.one * num / Camera.main.orthographicSize;
		Arrow.transform.position = _widgetToPoint.transform.position;
		ReloadArrow();
	}

	private void ApplyChangesBoosterAttack(bool enabled)
	{
	}

	private void ApplyChangesBoosterChest(bool enabled)
	{
	}

	private void ApplyChangesBoosterStorage(bool enabled)
	{
	}

	private void ApplyChangesInScrollView(bool enabled)
	{
		if (_widgetPrevious != null)
		{
			UIScrollView componentInParent = _widgetPrevious.transform.GetComponentInParent<UIScrollView>();
			if ((bool)componentInParent)
			{
				componentInParent.enabled = enabled;
			}
		}
	}

	private void ApplyChangesFirstSession(bool enabled)
	{
		ApplyChangesInScrollView(enabled);
		if ((!(_widgetPrevious != null) || !(_widgetToPoint != null) || !_widgetPrevious.GetComponent<InitScreenGameCellController>() || !_widgetToPoint.GetComponent<InitScreenGameCellController>()) && _widgetPrevious != null && _widgetToPoint != null && (bool)_widgetPrevious.GetComponent<InitScreenWorldCellController>() && (bool)_widgetToPoint.GetComponent<InitScreenWorldCellController>())
		{
			InitScreenWorldCellController component = _widgetPrevious.GetComponent<InitScreenWorldCellController>();
			InitScreenWorldCellController component2 = _widgetToPoint.GetComponent<InitScreenWorldCellController>();
			component2.setInitGameModeTutorial(component.GameMode, component.IdCampaing);
		}
	}

	private void ApplyChangesDragonBuy(bool enabled)
	{
	}

	public void EnabledCamera(bool enabled)
	{
		if (!enabled)
		{
			if (UIController.Instance != null)
			{
				UIController.Instance.LockCamera(true);
			}
		}
		else if (UIController.Instance != null && !UIController.Instance.HasViewControllersOpeneded())
		{
			UIController.Instance.UnlockCamera(false);
		}
	}

	public void ChangeDepthArrow(int depth)
	{
		Arrow.depth = depth;
	}

	public void ShowParticlesResources(ResourceData[] resources)
	{
		if (resources != null)
		{
			_coroutineParticle = StartCoroutine(ThrowParticles(resources));
		}
	}

	private IEnumerator ThrowParticles(ResourceData[] resources)
	{
		yield return new WaitForSeconds(0.5f);
		for (int i = 0; i < resources.Length; i++)
		{
			ThrowParticle(resources[i]);
			yield return new WaitForSeconds(0.3f);
		}
	}

	public void StopCoroutineParticle()
	{
		if (_coroutineParticle != null)
		{
			StopCoroutine(_coroutineParticle);
			_coroutineParticle = null;
		}
	}

	private void ThrowParticle(ResourceData resource)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelFeedResource")) as GameObject;
		gameObject.transform.SetParent(base.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel9"));
		gameObject.GetComponentInChildren<UILabel>().SetText(PrototypeHelper.FormatValueWithPoints(resource.Value));
		gameObject.GetComponentInChildren<UISprite>().spriteName = GameResourcesManager.GetIconResource(resource);
	}

	private void ApplyChangesDragonUpgrade(bool enabled)
	{
		float num = ((!ScreenResolution.Instance.IsAspectRatioBaseMobile) ? 1.1f : 1.35f);
		_widgetToPoint.transform.localScale = Vector3.one * num;
	}

	private IEnumerator OnChangeLayer(ContainerStorageItem cSI)
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(0.2f));
		GameObject g = cSI.GetItem();
		if ((bool)g)
		{
			g.transform.ChangeLayerAndChildrens(base.transform.gameObject.layer);
		}
	}

	private static Vector3 GetPositionOffset(Vector3 localPosition, float angleArrow)
	{
		Vector3 result = localPosition;
		if (angleArrow < 0f)
		{
			angleArrow = 360f - angleArrow;
		}
		float num = Mathf.Cos(DegToRad(angleArrow));
		float num2 = Mathf.Sin(DegToRad(angleArrow));
		if (num2 <= 0.001f && (double)num2 >= -0.001)
		{
			result.x = 0f;
		}
		else if (angleArrow > 180f)
		{
			result.x *= -1f;
		}
		if (num <= 0.001f && num >= 0f)
		{
			result.y = 0f;
		}
		else if (angleArrow > 90f && angleArrow < 270f)
		{
			result.y *= -1f;
		}
		result.y *= -1f;
		return result;
	}

	private void ReloadArrow()
	{
		UIRoot root = GetRoot(base.transform);
		Vector3 positionArrow = _step.PositionArrow;
		Vector3 vector = positionArrow.x * (float)root.manualWidth * Vector3.right + positionArrow.y * (float)root.manualHeight * Vector3.up;
		Arrow.transform.position = _widgetToPoint.transform.position;
		Arrow.transform.localPosition += vector;
		Vector3 position = Arrow.transform.position;
		Vector3 endPositionArrow = (Vector3.right * root.manualWidth + root.manualHeight * Vector3.up) * 5E-05f;
		Vector3 eulerAngles = Arrow.transform.rotation.eulerAngles;
		eulerAngles.z = _step.RotationAngle;
		Arrow.transform.rotation = Quaternion.Euler(eulerAngles);
		OnPositionArrowReload(position, endPositionArrow, _step.RotationAngle);
	}

	private void OnPositionArrowReload(Vector3 positionArrow, Vector3 endPositionArrow, float rotationArrow)
	{
		iTween.Stop(Arrow.gameObject);
		_startPosition = positionArrow;
		_endPosition = GetPositionOffset(endPositionArrow, rotationArrow);
		iTween.MoveTo(Arrow.gameObject, iTween.Hash("position", _startPosition + _endPosition, "time", 0.45f, "easetype", iTween.EaseType.easeOutCubic, "oncomplete", "OnRestart", "oncompletetarget", base.gameObject, "ignoretimescale", true));
	}

	private void OnPositionArrow(string nameElementToPoint, Vector3 localPosition, Vector3 endPositionArrow, float rotationArrow, bool hasCreateInstance, float scaleFactor, bool forceDisappearElement, GameObject objectToPoint = null)
	{
		GameObject gameObject = ((!(objectToPoint != null)) ? GameObject.Find(nameElementToPoint) : objectToPoint);
		if ((bool)gameObject)
		{
			iTween.Stop(gameObject, true);
			Arrow.transform.position = gameObject.transform.position;
			UIRoot root = GetRoot(gameObject.transform);
			Vector3 vector = localPosition.x * (float)root.manualWidth * Vector3.right + localPosition.y * (float)root.manualHeight * Vector3.up;
			Arrow.transform.localPosition += vector;
			GameObject gameObject2 = gameObject;
			if (hasCreateInstance)
			{
				gameObject2 = UnityEngine.Object.Instantiate(gameObject, gameObject.transform.position, gameObject.transform.rotation) as GameObject;
				gameObject2.name = gameObject.name;
				UIButton component = gameObject2.GetComponent<UIButton>();
				UIWidget component2 = gameObject2.GetComponent<UIWidget>();
				if ((bool)component2)
				{
					component2.depth = BackgroundWidget.depth + 1;
					component2.SetAnchor((GameObject)null);
					if ((bool)gameObject.GetComponent<UIWidget>())
					{
						component2.width = gameObject.GetComponent<UIWidget>().width;
						component2.height = gameObject.GetComponent<UIWidget>().height;
					}
				}
				if ((bool)component)
				{
					component.isEnabled = true;
					component.GetComponent<Collider>().enabled = true;
					component.defaultColor = Color.white;
				}
				_widgetPrevious = gameObject.transform;
				_widgetPrevious.gameObject.SetActive(!forceDisappearElement);
				gameObject2.transform.parent = base.transform.Find("Panel");
				gameObject2.transform.localScale = Vector3.one * scaleFactor;
				gameObject2.transform.position = gameObject.transform.position;
				_widgetToPoint = gameObject2.transform;
				_widgetToChangeLayer = GetParentPanel(gameObject2.transform);
				UnityEngine.Object.DestroyImmediate(BackgroundWidget.GetComponent<UIButton>());
				_widgetToChangeLayer.ChangeLayerAndChildrens(Arrow.gameObject.layer);
				ProxyPadController.Instance.PadNavigation.FocusForTutorial(_widgetToPoint.gameObject);
			}
			else
			{
				_canPressWidget = false;
				TutorialScreenPosition.gameObject.SetActive(false);
				BackgroundSprite.gameObject.SetActive(false);
				_widgetPrevious = gameObject.transform;
				_layer = _widgetPrevious.gameObject.layer;
				if (!_widgetPrevious.GetComponent<UIPanel>())
				{
					_addedPanel = true;
					UIPanel uIPanel = _widgetPrevious.gameObject.AddComponent<UIPanel>();
					uIPanel.depth = 120;
				}
				GetParentPanel(_widgetPrevious).ChangeLayerAndChildrens(Arrow.gameObject.layer);
				ProxyPadController.Instance.PadNavigation.FocusForTutorial(_widgetPrevious.gameObject);
			}
		}
		_startPosition = Arrow.transform.position;
		_endPosition = GetPositionOffset(endPositionArrow, rotationArrow);
		Arrow.transform.localScale = _scaleEndArrow;
		iTween.MoveTo(Arrow.gameObject, iTween.Hash("position", _startPosition + _endPosition, "time", 0.45f, "easetype", iTween.EaseType.easeOutCubic, "oncomplete", "OnRestart", "oncompletetarget", base.gameObject, "ignoretimescale", true));
	}

	private IEnumerator EnableButton()
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(1f));
		_canPressWidget = true;
		LabelSkip.SetKey("tid_tutorial_tap_to_skip");
	}

	private void OnRestart()
	{
		iTween.MoveTo(Arrow.gameObject, iTween.Hash("position", _startPosition, "time", 0.45f, "easetype", iTween.EaseType.linear, "oncomplete", "OnStart", "oncompletetarget", base.gameObject, "ignoretimescale", true));
	}

	private void OnStart()
	{
		iTween.MoveTo(Arrow.gameObject, iTween.Hash("position", _startPosition + _endPosition, "time", 0.45f, "delay", 0f, "easetype", iTween.EaseType.easeOutCubic, "oncomplete", "OnRestart", "oncompletetarget", base.gameObject, "ignoretimescale", true));
	}

	public void RestorePreviousStateLayers()
	{
		if (_widgetToChangeLayer != null)
		{
			if (_widgetPrevious != null)
			{
				if (_addedPanel)
				{
					UnityEngine.Object.Destroy(_widgetPrevious.GetComponent<UIPanel>());
					_addedPanel = false;
				}
				_widgetPrevious.gameObject.SetActive(true);
			}
			UnityEngine.Object.Destroy(_widgetToChangeLayer.gameObject);
		}
		else if ((bool)_widgetPrevious)
		{
			if (_addedPanel)
			{
				UnityEngine.Object.Destroy(_widgetPrevious.GetComponent<UIPanel>());
				_addedPanel = false;
			}
			GetParentPanel(_widgetPrevious).ChangeLayerAndChildrens(_layer);
		}
	}

	public void SetSizeTooltipShip(string name)
	{
		TooltipResize componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<TooltipResize>(_widgetToPoint.transform);
		if ((bool)componentInChildrenRecursive)
		{
			componentInChildrenRecursive.cam = cameraTutorial.GetComponent<Camera>();
			componentInChildrenRecursive.ZoomOut = 1f;
		}
	}

	private void OnDestroy()
	{
		EnabledCamera(true);
		DisableTextures();
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, TapSkip);
	}

	public void FlipArrow()
	{
		Vector3 eulerAngles = Arrow.transform.rotation.eulerAngles;
		eulerAngles.z *= -1f;
		Arrow.transform.rotation = Quaternion.Euler(eulerAngles);
		_endPosition.x *= -1f;
	}

	private Transform GetParentPanel(Transform child)
	{
		if ((bool)child.GetComponent<UIPanel>() || child.parent == null)
		{
			return child;
		}
		return GetParentPanel(child.parent);
	}

	private void TapSkip()
	{
		if (_canPressWidget && _loadSkipScreen)
		{
			TapToSkip();
		}
	}
}
