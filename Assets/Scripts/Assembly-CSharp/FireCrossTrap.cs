using System.Collections.Generic;
using UnityEngine;

public class FireCrossTrap : MonoBehaviour
{
	private const float kDiameter = 0.75f;

	public int Lines = 1;

	public int BallsPerLine = 3;

	public float FireBallDistance = 0.25f;

	public float AngularSpeed = 30f;

	public float Delay;

	private List<GameObject> _lines;

	private float _timeCounter;

	private void Start()
	{
		_lines = new List<GameObject>();
		for (int i = 0; i < Lines; i++)
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "Line_" + i;
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = base.transform.up * 0.4f;
			_lines.Add(gameObject);
			for (int j = 0; j < BallsPerLine; j++)
			{
				GameObject gameObject2 = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CrossFireBall", ResourcesFolderPathHelper.TRAPS))) as GameObject;
				gameObject2.name = "FireBall";
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.transform.localPosition = Vector3.forward * 0.5f + Vector3.forward * FireBallDistance * j + Vector3.forward * 0.75f * (j + 1);
			}
			gameObject.transform.localScale = Vector3.one;
		}
	}

	private void Update()
	{
		_timeCounter += Time.deltaTime;
		for (int i = 0; i < Lines; i++)
		{
			_lines[i].transform.localRotation = Quaternion.Euler(Vector3.up * (360f / (float)Lines) * i + Vector3.up * (_timeCounter - Delay) * AngularSpeed);
		}
	}
}
