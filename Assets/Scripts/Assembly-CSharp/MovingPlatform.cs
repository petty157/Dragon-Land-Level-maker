using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
	public List<GameObject> MovingPositions;

	public float QuietTime = 1f;

	public float Speed = 1f;

	public bool Quiet;

	private int _origin;

	private int _dest;

	private float _timeCount;

	private void Start()
	{
		_origin = 0;
		_dest = 1;
		GetComponent<Rigidbody>().isKinematic = true;
	}

	private void FixedUpdate()
	{
		if (!Quiet)
		{
			Move();
		}
	}

	private void OnDrawGizmos()
	{
		if (MovingPositions.Count <= 1)
		{
			return;
		}
		bool flag = true;
		GameObject gameObject = null;
		foreach (GameObject movingPosition in MovingPositions)
		{
			if (flag)
			{
				gameObject = movingPosition;
				flag = false;
			}
			else
			{
				Gizmos.color = Color.blue;
				Gizmos.DrawLine(gameObject.transform.position, movingPosition.transform.position);
				gameObject = movingPosition;
			}
		}
	}

	private void Move()
	{
		_timeCount += Time.fixedDeltaTime;
		float num = Vector3.Distance(MovingPositions[_origin].transform.position, MovingPositions[_dest].transform.position) / Speed;
		Vector3 position = Vector3.Lerp(MovingPositions[_origin].transform.position, MovingPositions[_dest].transform.position, _timeCount / num);
		GetComponent<Rigidbody>().MovePosition(position);
		if (_timeCount / num >= 1f)
		{
			StartCoroutine(changeDest());
		}
	}

	private IEnumerator changeDest()
	{
		Quiet = true;
		yield return new WaitForSeconds(QuietTime);
		_timeCount = 0f;
		_origin = _dest;
		_dest = (_dest + 1) % MovingPositions.Count;
		Quiet = false;
	}
}
