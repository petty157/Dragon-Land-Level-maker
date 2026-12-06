using System.Collections.Generic;

public class PopupInitialPriorityData
{
	private Dictionary<int, PriorityPopups> _priorityDic;

	private bool _stopOpening;

	public PopupInitialPriorityData(Dictionary<int, PriorityPopups> aDic)
	{
		_priorityDic = aDic;
	}

	private bool CanOpenPopup()
	{
		return !TutorialManager.Instance.IsTutorialActive() && !NodeMapHelper.IsFirstSessionEpisodes();
	}

	public void OpenPopups()
	{
		if (!SharedDataDragon.Instance.IsOpenedPriorityPopup())
		{
			SharedDataDragon.Instance.OpenPriorityPopup(true);
			if (CanOpenPopup())
			{
				foreach (KeyValuePair<int, PriorityPopups> item in _priorityDic)
				{
					Open(item.Value);
					if (_stopOpening)
					{
						break;
					}
				}
			}
		}
		if (!_stopOpening)
		{
			SharedDataDragon.Instance.OpenPopupAfterEvent(false);
		}
		else
		{
			_stopOpening = false;
		}
	}

	private void Open(PriorityPopups pp)
	{
		if (pp == PriorityPopups.MESSAGE_CENTER && SharedDataDragon.Instance.nodeMapPopUpController.FirstTimeEnter && SharedDataDragon.Instance.CanShowInboxMessageCenter())
		{
			_stopOpening = true;
			SharedDataDragon.Instance.nodeMapPopUpController.ShowInbox();
			SharedDataDragon.Instance.nodeMapPopUpController.FirstTimeEnter = false;
		}
	}
}
