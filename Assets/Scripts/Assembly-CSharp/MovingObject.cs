using System.Collections;
using UnityEngine;

public class MovingObject : MonoBehaviour
{
	public Transform pathObject;

	public float TimeM = 1f;

	public float delay = 1f;

	private int _idPathObject;

	private bool _canMove;

	private float _fixedDeltaTime;

	private Vector3 _startPosition;

	private void Start()
	{
		_startPosition = base.transform.position;
		_canMove = true;
		if ((bool)pathObject)
		{
			StartCoroutine(StartConfiguration());
		}
	}

	private void FixedUpdate()
	{
		if (_canMove && (bool)pathObject)
		{
			_fixedDeltaTime += Time.fixedDeltaTime;
			Vector3 position = Vector3.Lerp(_startPosition, pathObject.GetChild(_idPathObject % pathObject.childCount).position, _fixedDeltaTime / TimeM);
			base.transform.GetComponent<Rigidbody>().MovePosition(position);
		}
	}

	private IEnumerator StartConfiguration()
	{
		yield return new WaitForSeconds(delay);
		StartCoroutine(NextPoint());
	}

	private IEnumerator NextPoint()
	{
		_idPathObject++;
		int index = _idPathObject % pathObject.childCount;
		float t = pathObject.GetChild(index).GetComponent<PlatformPathNode>().Time;
		if (t != -1f)
		{
			TimeM = t;
		}
		float waitTime = pathObject.GetChild(index).GetComponent<PlatformPathNode>().WaitingTime;
		if (waitTime != -1f)
		{
			delay = waitTime;
		}
		_canMove = false;
		yield return new WaitForSeconds(delay);
		_canMove = true;
		_fixedDeltaTime = 0f;
		_startPosition = base.transform.position;
		yield return new WaitForSeconds(TimeM);
		yield return StartCoroutine(NextPoint());
	}

	protected void OnDrawGizmosPlatform()
	{
		if ((bool)pathObject && pathObject.childCount > 1)
		{
			bool flag = true;
			Transform transform = null;
			foreach (Transform item in pathObject)
			{
				if (flag)
				{
					transform = item;
					flag = false;
					continue;
				}
				Gizmos.color = Color.blue;
				if (transform != null && item != null)
				{
					Gizmos.color = Color.blue;
					Gizmos.DrawLine(transform.transform.position, item.position);
					transform = item;
				}
			}
		}
		if (pathObject != null && pathObject.childCount >= 3)
		{
			Gizmos.color = Color.red;
			Transform child = pathObject.GetChild(pathObject.childCount - 1);
			Gizmos.DrawLine(child.position, pathObject.GetChild(0).position);
		}
	}
}
