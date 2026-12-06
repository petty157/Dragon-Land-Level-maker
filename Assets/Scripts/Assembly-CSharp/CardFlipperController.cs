using System;
using UnityEngine;

public class CardFlipperController : MonoBehaviour
{
	public ShownObj Shown;

	public float TimeAnimation = 0.3f;

	public FlipDirection Direction;

	public GameObject ObjA;

	public GameObject ObjB;

	private GameObject _fromObj;

	private GameObject _toObj;

	private TweenRotation _twr;

	private EventDelegate _ed;

	private Action finishCallback;

	private EventDelegate finishEventDelegate;

	private void Start()
	{
		ObjA.SetActive(Shown == ShownObj.A);
		ObjB.SetActive(Shown != ShownObj.A);
		_ed = new EventDelegate(delegate
		{
			EndFlip();
		});
	}

	public void AddFinishCallback(Action callback)
	{
		finishCallback = callback;
		finishEventDelegate = new EventDelegate(delegate
		{
			if (finishCallback != null)
			{
				finishCallback();
			}
			_twr.RemoveOnFinished(finishEventDelegate);
		});
	}

	public void RemoveCallback()
	{
		finishCallback = null;
	}

	public void ForceShow(ShownObj side)
	{
		Shown = side;
		ObjA.SetActive(Shown == ShownObj.A);
		ObjB.SetActive(Shown != ShownObj.A);
		if (Shown == ShownObj.A)
		{
			ObjA.transform.localRotation = Quaternion.identity;
		}
		if (Shown == ShownObj.B)
		{
			ObjB.transform.localRotation = Quaternion.identity;
		}
	}

	public void FlipTo(ShownObj side)
	{
		if (side == Shown)
		{
			if (finishCallback != null)
			{
				finishCallback();
			}
		}
		else
		{
			Flip();
		}
	}

	private Vector3 GetVector3Rotation()
	{
		if (Direction == FlipDirection.Horizontal)
		{
			return new Vector3(0f, 90f, 0f);
		}
		if (Direction == FlipDirection.Vertical)
		{
			return new Vector3(90f, 0f, 0f);
		}
		return Vector3.zero;
	}

	public void Flip()
	{
		if (Shown == ShownObj.A)
		{
			Shown = ShownObj.B;
			_fromObj = ObjA;
			_toObj = ObjB;
		}
		else
		{
			Shown = ShownObj.A;
			_fromObj = ObjB;
			_toObj = ObjA;
		}
		_twr = TweenRotation.Begin(_fromObj, TimeAnimation, Quaternion.Euler(Vector3.zero));
		_twr.from = Vector3.zero;
		_twr.to = GetVector3Rotation();
		_twr.AddOnFinished(_ed);
	}

	private void EndFlip()
	{
		_fromObj.SetActive(false);
		_toObj.SetActive(true);
		_twr.RemoveOnFinished(_ed);
		_twr = TweenRotation.Begin(_toObj, TimeAnimation, Quaternion.Euler(GetVector3Rotation()));
		_twr.from = GetVector3Rotation();
		_twr.to = Vector3.zero;
		if (finishEventDelegate != null)
		{
			_twr.AddOnFinished(finishEventDelegate);
		}
	}
}
