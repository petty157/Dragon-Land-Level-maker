using System.Collections.Generic;
using UnityEngine;

public class SplineCamera : MonoBehaviour
{
	public List<GameObject> pointsSpline;

	private GameObject _player;

	private int _indexSpline;

	private void Start()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
	}

	private void Update()
	{
		if (!_player)
		{
			_player = GameObject.FindGameObjectWithTag("Player");
		}
	}

	private Vector3 getRelativePosition(Transform origin, Vector3 position)
	{
		Vector3 lhs = position - origin.position;
		Vector3 zero = Vector3.zero;
		zero.x = Vector3.Dot(lhs, origin.right.normalized);
		zero.y = Vector3.Dot(lhs, origin.up.normalized);
		zero.z = Vector3.Dot(lhs, origin.forward.normalized);
		return zero;
	}

	public void setIndex(int index)
	{
		_indexSpline = index;
	}

	private void FixedUpdate()
	{
		float a = Vector2.Distance(new Vector2(_player.transform.position.x, _player.transform.position.z), new Vector2(pointsSpline[_indexSpline].transform.position.x, pointsSpline[_indexSpline].transform.position.z));
		float num = Vector2.Distance(new Vector2(pointsSpline[_indexSpline + 1].transform.position.x, pointsSpline[_indexSpline + 1].transform.position.z), new Vector2(pointsSpline[_indexSpline].transform.position.x, pointsSpline[_indexSpline].transform.position.z));
		a = Mathf.Min(a, num);
		Quaternion b = Quaternion.Lerp(pointsSpline[_indexSpline].transform.rotation, pointsSpline[_indexSpline + 1].transform.rotation, a / num);
		Camera.main.transform.rotation = Quaternion.Lerp(Camera.main.transform.rotation, b, 0.1f);
		Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, -Camera.main.transform.forward * 6.68f + _player.transform.position + Vector3.up, 0.3f);
	}
}
