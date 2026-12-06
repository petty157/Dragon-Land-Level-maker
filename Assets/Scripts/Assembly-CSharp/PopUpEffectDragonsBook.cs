using System.Collections.Generic;
using UnityEngine;

public class PopUpEffectDragonsBook : ViewController
{
	public UIScrollView ScrollView;

	public GameObject ScrollViewContainer;

	public UILabel ScreenTitle;

	private int _currentDragon;

	private int _dragonIdToSave;

	private bool _saveDragon;

	public static PopUpEffectDragonsBook Create()
	{
		GameObject original = Resources.Load("Popups/PopupDragonBook") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectDragonsBook component = gameObject.GetComponent<PopUpEffectDragonsBook>();
		component.Init();
		return component;
	}

	public void CreateContainer(int i, int element)
	{
		DragonData dragonData = null;
		GameObject gameObject = Object.Instantiate(ResourcesEx.Load("ContainerChangeDragon")) as GameObject;
		gameObject.name = "ContainerChangeDragon" + i;
		bool flag = false;
		dragonData = GameData.Instance.GetDragonById(i);
		flag = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(i));
		ContainerDragonBook component = gameObject.GetComponent<ContainerDragonBook>();
		if (component != null)
		{
			component.EventChangeDragon += HandleEventChangeDragon;
			component.EventTooltip += HandleEventTooltip;
			component.CanChangeDragon = true;
			component.IsInShop = false;
			component.IsInSkinsShop = false;
			component.IsDragonsBook = true;
			component.reloadParams(flag, dragonData, i);
		}
		gameObject.transform.parent = ScrollViewContainer.transform;
		gameObject.transform.localPosition = Vector3.right * 250f * element + Vector3.forward * 10f;
		gameObject.transform.localScale = Vector3.one;
		ScrollViewContainer.SetActive(true);
	}

	public override void Init()
	{
		base.Init();
		InitViewPort();
		ReloadDragons();
	}

	private void InitViewPort()
	{
		if (!ScreenResolution.Instance.IsAspectRatioBaseMobile)
		{
			SetViewPortRect(new Rect(0.095f, 0f, 0.81f, 1f), DLUIController.GUILayer5);
		}
		else if (ScreenResolution.Instance.IsAspectRatioPanoramic)
		{
			SetViewPortRect(new Rect(0.072f, 0f, 0.855f, 1f), DLUIController.GUILayer5);
		}
		else
		{
			SetViewPortRect(new Rect(0.085f, 0f, 0.83f, 1f), DLUIController.GUILayer5);
		}
	}

	private void ReloadDragons()
	{
		InitViewPort();
		ReloadAllDragons();
		ScrollView.ResetPosition();
		ScrollView.GetComponent<UIPanel>().Refresh();
		if (_currentDragon > 2)
		{
			ScrollViewContainer.transform.localPosition -= Vector3.right * 400f * (_currentDragon - 2);
		}
	}

	private void ReloadYourDragons()
	{
		int num = 0;
		foreach (KeyValuePair<int, DragonUserState> item in UserState.Instance.GetDragonsOwned)
		{
			CreateContainer(item.Key, num);
			num++;
		}
	}

	private void ReloadAllDragons()
	{
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			if (i == UserState.Instance.CurrentDragonID)
			{
				_currentDragon = i;
			}
			CreateContainer(i, i);
		}
	}

	private void HandleEventTooltip(object sender, OnTooltip e)
	{
	}

	private void HandleEventChangeDragon(object sender, OnChangeDragon e)
	{
		if (!IGameController.IGCInstance)
		{
			if (e._container.isDragonOwned())
			{
				_dragonIdToSave = e._container._idDragon;
				_saveDragon = true;
				UserState.Instance.ChangeDragon(_dragonIdToSave, false);
				if (SharedDataDragon.Instance.nodeMapController != null)
				{
					SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
				}
				e._container.PlayDragonAnimation();
			}
		}
		else
		{
			if (e._container.isDragonOwned())
			{
				_dragonIdToSave = e._container._idDragon;
				_saveDragon = true;
				ChangeDragonEffect changeDragonEffect = GameController.instance.gameObject.AddComponent<ChangeDragonEffect>();
				changeDragonEffect.IdNewDragon = _dragonIdToSave;
			}
			OnClose();
		}
	}

	public void onclickPlay()
	{
	}

	public void ClosePopup()
	{
		OnClose();
		SetViewPortRect(new Rect(0f, 0f, 1f, 1f), DLUIController.GUILayer5);
		if (_saveDragon)
		{
			UserState.Instance.ChangeDragon(_dragonIdToSave);
		}
	}
}
