using System.Collections.Generic;
using UnityEngine;

public class HighScoreCheckPointsController : MonoBehaviour
{
	public UIScrollView scrollView;

	public GameObject checkPoingGO;

	public GameObject parentGO;

	private bool _needToBeCentered;

	private bool _canBeCentered;

	private GameObject _objectToCenter;

	private MicroSeriesUserState _msus;

	private List<GameObject> _objects = new List<GameObject>();

	private List<HighScoreCheckPoint> _wayPointsGOList = new List<HighScoreCheckPoint>();

	private UICenterOnChild _center;

	private UIGrid _grid;

	public void DestroyCheckPoints()
	{
		for (int i = 0; i < _objects.Count; i++)
		{
			NGUITools.Destroy(_objects[i]);
		}
		_objects.Clear();
		_wayPointsGOList.Clear();
	}

	public void Init()
	{
		_needToBeCentered = false;
		_canBeCentered = false;
		_objects.Clear();
		_wayPointsGOList.Clear();
		_objectToCenter = null;
		_msus = UserState.Instance.GetCurrentMicroSerie();
		_grid = parentGO.GetComponent<UIGrid>();
		_center = parentGO.GetComponent<UICenterOnChild>();
		if (_center != null)
		{
			_center.enabled = false;
		}
		if (_grid != null)
		{
			List<int> microLevelWaypoints = UserState.Instance.GetMicroLevelWaypoints();
			for (int i = 0; i < microLevelWaypoints.Count; i++)
			{
				CreateNewWayPoint(microLevelWaypoints[i]);
			}
			_grid.repositionNow = true;
			_grid.Reposition();
			scrollView.ResetPosition();
			if (_msus.WaypointsCleared > 0)
			{
				AnimateClearedWayPoints();
			}
			else if (_needToBeCentered)
			{
				_canBeCentered = true;
			}
		}
	}

	private void Update()
	{
		if (_canBeCentered && _center != null && _objectToCenter != null)
		{
			_center.enabled = true;
			_center.CenterOn(_objectToCenter.transform);
			_center.onFinished = DisableCenterOnChild;
		}
	}

	private void DisableCenterOnChild()
	{
		_center.enabled = false;
		_canBeCentered = false;
	}

	private void CreateNewWayPoint(int wayPoint)
	{
		GameObject gameObject = NGUITools.AddChild(parentGO, checkPoingGO);
		if (!(gameObject != null))
		{
			return;
		}
		_objects.Add(gameObject);
		gameObject.name = "Checkpoint " + wayPoint;
		gameObject.SetActive(true);
		HighScoreCheckPoint component = gameObject.GetComponent<HighScoreCheckPoint>();
		if (_msus.WaypointsCleared > 0)
		{
			if (_msus.WhichWaypointsCleared.Contains(wayPoint))
			{
				component.Init(wayPoint, true);
				_wayPointsGOList.Add(component);
				if (CheckIfNeedToBeCentered(wayPoint))
				{
					_needToBeCentered = true;
				}
				return;
			}
		}
		else if (UserState.Instance.IsWaypointCleared(wayPoint) && CheckIfNeedToBeCentered(wayPoint))
		{
			_objectToCenter = gameObject;
			_needToBeCentered = true;
		}
		component.Init(wayPoint);
	}

	private bool CheckIfNeedToBeCentered(int i)
	{
		int num = UserState.Instance.GetMicroLevelWaypoints().IndexOf(i);
		return num > 2;
	}

	private void AnimateClearedWayPoints(int currentAnimatedWayPoint = -1)
	{
		if (this == null)
		{
			return;
		}
		currentAnimatedWayPoint++;
		if (currentAnimatedWayPoint < _wayPointsGOList.Count)
		{
			if (_center != null && _wayPointsGOList[currentAnimatedWayPoint] != null && _needToBeCentered)
			{
				_center.enabled = true;
				_center.CenterOn(_wayPointsGOList[currentAnimatedWayPoint].transform);
				_center.onFinished = DisableCenterOnChild;
			}
			_wayPointsGOList[currentAnimatedWayPoint].AnimateWayPoint(currentAnimatedWayPoint, AnimateClearedWayPoints);
		}
	}
}
