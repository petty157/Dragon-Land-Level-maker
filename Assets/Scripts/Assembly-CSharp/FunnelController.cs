using System.Collections.Generic;
using UnityEngine;

public class FunnelController : MonoBehaviour
{
	private string _idCurrentFunnel;

	private int _numTrackingComplete;

	private int _numFunnels;

	public List<GameObject> Funnels = new List<GameObject>();

	private string _idMaxFunner;

	private string _levelFunnel;

	private bool _sendFunnels;

	public int FunnelsCompleted
	{
		get
		{
			return _numTrackingComplete;
		}
		set
		{
			_numTrackingComplete = value;
		}
	}

	public int NumFunnels
	{
		get
		{
			return _numFunnels;
		}
	}

	public int FunnelCheckpointRaw
	{
		get
		{
			return _numTrackingComplete;
		}
	}

	private void Start()
	{
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			_levelFunnel = levelById.Funnel;
			_numFunnels = base.transform.childCount;
			for (int i = 0; i < _numFunnels; i++)
			{
				Funnels.Add(base.transform.GetChild(i).gameObject);
			}
			_sendFunnels = _levelFunnel != null && _levelFunnel != "-1";
		}
	}

	public void CheckUpdateFunnerForwardAndBackward(GameObject funnelG, bool isForward)
	{
		string text = funnelG.name;
		if (isForward)
		{
			_idCurrentFunnel = text;
		}
		else
		{
			int num = Funnels.IndexOf(funnelG);
			if (num == 0)
			{
				_idCurrentFunnel = string.Empty;
			}
			else
			{
				_idCurrentFunnel = Funnels[num - 1].name;
			}
		}
		if (_idMaxFunner.CompareTo(text) < 0)
		{
			_idMaxFunner = text;
			_numTrackingComplete++;
		}
	}

	public void CheckUpdateFunner(string funnel)
	{
		if (funnel.CompareTo(_idCurrentFunnel) > 0)
		{
			_idCurrentFunnel = funnel;
			_numTrackingComplete++;
			if (_sendFunnels)
			{
				EventTrackerHelper.Funnel("MapPosition", _levelFunnel + _idCurrentFunnel);
			}
		}
	}
}
