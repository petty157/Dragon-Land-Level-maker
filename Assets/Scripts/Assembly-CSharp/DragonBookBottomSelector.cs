using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonBookBottomSelector : MonoBehaviour
{
	private const string DRAGON_BOOK_CELL_CONTROLLER_NAME_PREFIX = "DragonBookCellController";

	public TweenPosition scrollViewMove;

	public GameObject backgroundElement;

	public UIScrollView scroll;

	public UIGrid grid;

	public GameObject cellPrefab;

	public GameObject bottomScroll;

	public List<GameObject> cameras;

	public InitCommonUIElementsController icUIec;

	private bool _canPress = true;

	private List<DragonBookCellController> listCells = new List<DragonBookCellController>();

	private DragonBookCellController selectedCell;

	private UIPanel scrollPanel;

	private ZoomRotateObject zoomRotateObject;

	public Action closeCallback;

	public Action deactivateCallback;

	public bool CanPress
	{
		get
		{
			return _canPress;
		}
	}

	private void Awake()
	{
		scrollPanel = scroll.GetComponent<UIPanel>();
	}

	private void FillScroll()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(RemoveAndClose, false);
		}
		DestroyListCells();
		cellPrefab.SetActive(false);
		bool flag = IGameController.IGCInstance != null;
		bool flag2 = UnityEngine.Object.FindObjectOfType<PopUpEffectPlay>() != null;
		bool flag3 = NodemapScenesController.Instance != null && NodemapScenesController.Instance.MultiplayerIsValid && NodemapScenesController.Instance.MultiPlayerRankingUI.isActiveAndEnabled;
		GameObject gameObject = null;
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		List<DragonUserState> list = null;
		UserState instance = UserState.Instance;
		list = ((!flag || levelById == null || !levelById.DragonRequirements.IsSkillRequirement()) ? new List<DragonUserState>(instance.GetDragonsOwned.Values) : instance.GetOwnedDragonsBySpecialSkill(levelById));
#if UNITY_EDITOR
		if (DL_LocalGameplayData.Active)
		{
			list = new List<DragonUserState>(instance.GetDragonsOwned.Values);
			list.Sort(delegate(DragonUserState a, DragonUserState b) { return a.DragonDataRef.ShopOrder.CompareTo(b.DragonDataRef.ShopOrder); });
		}
#endif
		for (int i = 0; i < list.Count; i++)
		{
			gameObject = NGUITools.AddChild(grid.gameObject, cellPrefab);
			gameObject.SetActive(true);
			AttachDragScrollView(gameObject);
			DragonUserState dragonUserState = list[i];
			DragonBookCellController component = gameObject.GetComponent<DragonBookCellController>();
			component.name = "DragonBookCellController" + dragonUserState.Id;
			if (flag2)
			{
				int currentLevel = instance.CurrentLevel;
				LevelData levelById2 = GameData.Instance.GetLevelById(currentLevel);
				component.InitInPopupPlay(i, dragonUserState, this, levelById2.DragonRequirements);
			}
			else if (flag)
			{
				component.InitInGame(i, dragonUserState, this);
			}
			else if (flag3)
			{
				component.InitInTournamentController(i, dragonUserState, this);
			}
			else
			{
				component.Init(i, dragonUserState, dragonUserState.SelectedSkin, this);
			}
			if (dragonUserState.Id == instance.CurrentDragonID)
			{
				selectedCell = component;
			}
			listCells.Add(component);
		}
		if (!flag && !flag2)
		{
			gameObject = NGUITools.AddChild(grid.gameObject, cellPrefab);
			gameObject.SetActive(true);
			AttachDragScrollView(gameObject);
			DragonBookCellController component2 = gameObject.GetComponent<DragonBookCellController>();
			component2.Init(-1, null, 0, this);
			listCells.Add(component2);
		}
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			AddSupportPad();
		}
		grid.sorting = UIGrid.Sorting.None;
		grid.pivot = ((listCells.Count > 3) ? UIWidget.Pivot.Left : UIWidget.Pivot.Center);
		ResetScrollPosition();
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	private void AttachDragScrollView(GameObject go)
	{
		if (go == null || scroll == null) return;
		UIDragScrollView dsv = go.GetComponent<UIDragScrollView>();
		if (dsv == null)
		{
			dsv = go.AddComponent<UIDragScrollView>();
		}
		dsv.scrollView = scroll;
		Collider[] colliders = go.GetComponentsInChildren<Collider>(true);
		for (int i = 0; i < colliders.Length; i++)
		{
			UIDragScrollView cdsv = colliders[i].GetComponent<UIDragScrollView>();
			if (cdsv == null)
			{
				cdsv = colliders[i].gameObject.AddComponent<UIDragScrollView>();
			}
			cdsv.scrollView = scroll;
		}
	}

	private void AddSupportPad()
	{
		UICenterOnChild component = grid.GetComponent<UICenterOnChild>();
		if (listCells.Count < 4)
		{
			UnityEngine.Object.Destroy(component);
		}
		else if (!component)
		{
			grid.gameObject.AddComponent<UICenterOnChild>();
		}
		for (int i = 0; i < listCells.Count; i++)
		{
			if (i == 0)
			{
				string next = ((listCells.Count <= 1) ? string.Empty : listCells[i + 1].Button.name);
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(listCells[i].Button, next, string.Empty, false, true);
			}
			else if (i == listCells.Count - 1)
			{
				string previous = ((listCells.Count <= 1) ? string.Empty : listCells[i - 1].GetComponent<UIButton>().name);
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(listCells[i].Button, string.Empty, previous, false, false);
			}
			else
			{
				string previous2 = listCells[i - 1].Button.name;
				string next2 = listCells[i + 1].Button.name;
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(listCells[i].Button, next2, previous2, false, false);
			}
		}
	}

	private void FillSkinsScroll()
	{
		DestroyListCells();
		cellPrefab.SetActive(false);
		int dragonToUpgrade = SharedDataDragon.Instance.dragonToUpgrade;
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonToUpgrade);
		List<SkinsDragon> dragonSkinsByDragonIdInStoreAndOwned = GameData.Instance.GetDragonSkinsByDragonIdInStoreAndOwned(dragonToUpgrade);
		GameObject gameObject = null;
		for (int i = 0; i < dragonSkinsByDragonIdInStoreAndOwned.Count; i++)
		{
			gameObject = NGUITools.AddChild(grid.gameObject, cellPrefab);
			gameObject.SetActive(true);
			AttachDragScrollView(gameObject);
			DragonBookCellController component = gameObject.GetComponent<DragonBookCellController>();
			component.name = "DragonBookCellController" + dragonSkinsByDragonIdInStoreAndOwned[i].SkinID;
			component.InitInSkinSelector(i, dragonOwnedById, dragonSkinsByDragonIdInStoreAndOwned[i].SkinID, this);
			if (dragonSkinsByDragonIdInStoreAndOwned[i].SkinID == UserState.Instance.GetCurrentSelectedSkin())
			{
				selectedCell = component;
			}
			listCells.Add(component);
		}
		grid.sorting = UIGrid.Sorting.None;
		grid.pivot = ((listCells.Count > 3) ? UIWidget.Pivot.Left : UIWidget.Pivot.Center);
		ResetScrollPosition();
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			AddSupportPad();
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	private void FillBoostersScroll()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(RemoveAndClose, false);
		}
		foreach (DragonBookCellController listCell in listCells)
		{
			NGUITools.Destroy(listCell.gameObject);
		}
		listCells.Clear();
		cellPrefab.SetActive(false);
		List<ItemData> list = new List<ItemData>(GameData.Instance.GetItems());
		GameObject gameObject = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].ItemCategory == PowerUpCategory.PREMIUM && list[i].CanStore && (!GUIMain.Instance.LifeBoss.gameObject.activeInHierarchy || (GUIMain.Instance.LifeBoss.gameObject.activeInHierarchy && list[i].ItemType != PowerUpType.INVULNERABLE)))
			{
				gameObject = NGUITools.AddChild(grid.gameObject, cellPrefab);
				gameObject.SetActive(true);
				AttachDragScrollView(gameObject);
				DragonBookCellController component = gameObject.GetComponent<DragonBookCellController>();
				component.name = "DragonBookCellController" + list[i].Name;
				component.InitInGameBooster(i, list[i], this);
				listCells.Add(component);
			}
		}
		grid.sorting = UIGrid.Sorting.None;
		grid.pivot = ((listCells.Count > 3) ? UIWidget.Pivot.Left : UIWidget.Pivot.Center);
		ResetScrollPosition();
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	public void SetDragonSelected(int index)
	{
		selectedCell.UnselectDragon();
		selectedCell = listCells[index];
	}

	public void Open(ZoomRotateObject zoom = null)
	{
		if (zoom != null)
		{
			zoomRotateObject = zoom;
			zoomRotateObject.LockCamera = true;
		}
		for (int i = 0; i < cameras.Count; i++)
		{
			cameras[i].SetActive(true);
		}
		if (GameController.instance == null)
		{
			UIController.Instance.LockCamera(true);
		}
		backgroundElement.SetActive(true);
		base.gameObject.SetActive(true);
		TutorialManager.Instance.ThrowEvent();
		bottomScroll.SetActive(true);
		FillScroll();
		scrollViewMove.Play(true);
		_canPress = false;
		StartCoroutine(CanSelectDragon());
	}

	private IEnumerator CanSelectDragon()
	{
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.FreeLevelActive)yield return new WaitForSecondsRealtime(1f);
        else
#endif
        yield return new WaitForSeconds(1f);
		_canPress = true;
	}

	public void OpenSkins(ZoomRotateObject zoom = null)
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(RemoveAndClose, false);
		}
		if (zoom != null)
		{
			zoomRotateObject = zoom;
			zoomRotateObject.LockCamera = true;
		}
		for (int i = 0; i < cameras.Count; i++)
		{
			cameras[i].SetActive(true);
		}
		backgroundElement.SetActive(true);
		base.gameObject.SetActive(true);
		TutorialManager.Instance.ThrowEvent();
		bottomScroll.SetActive(true);
		FillSkinsScroll();
		scrollViewMove.Play(true);
	}

	public void OpenBoosters()
	{
		for (int i = 0; i < cameras.Count; i++)
		{
			cameras[i].SetActive(true);
		}
		backgroundElement.SetActive(true);
		base.gameObject.SetActive(true);
		TutorialManager.Instance.ThrowEvent();
		bottomScroll.SetActive(true);
		FillBoostersScroll();
		scrollViewMove.Play(true);
	}

	public void RemoveAndClose()
	{
		if (!TutorialManager.Instance.IsTutorialActive())
		{
			closeCallback = null;
			Close();
			if (UIController.Instance != null)
			{
				UIController.Instance.RegisterBackButtonToUIController();
			}
		}
	}

	public void Close()
	{
		backgroundElement.SetActive(false);
		if (closeCallback != null)
		{
			closeCallback();
		}
		closeCallback = null;
		scrollViewMove.Play(false);
		scrollViewMove.SetOnFinished(Deactivate);
	}

	private void Deactivate()
	{
		if (zoomRotateObject != null)
		{
			zoomRotateObject.LockCamera = false;
			zoomRotateObject = null;
		}
		for (int i = 0; i < cameras.Count; i++)
		{
			cameras[i].SetActive(false);
		}
		if (GameController.instance == null && UnityEngine.Object.FindObjectOfType<PopUpEffectPlay>() == null)
		{
			UIController.Instance.UnlockCamera();
		}
		base.gameObject.SetActive(false);
		bottomScroll.SetActive(false);
		scrollViewMove.RemoveOnFinished(new EventDelegate(Deactivate));
		DestroyListCells();
		if (deactivateCallback != null)
		{
			deactivateCallback();
		}
		deactivateCallback = null;
	}

	private void DestroyListCells()
	{
		for (int i = 0; i < listCells.Count; i++)
		{
			NGUITools.Destroy(listCells[i].gameObject);
		}
		listCells.Clear();
	}

	private void ResetScrollPosition()
	{
		grid.Reposition();
		scroll.ResetPosition();
		if (grid.pivot == UIWidget.Pivot.Center)
		{
			Vector3 localPosition = scroll.transform.localPosition;
			localPosition.x = 0f;
			scroll.transform.localPosition = localPosition;
			Vector2 clipOffset = scrollPanel.clipOffset;
			clipOffset.x = 0f;
			scrollPanel.clipOffset = clipOffset;
		}
	}
}
