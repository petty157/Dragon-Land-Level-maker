using System;
using UnityEngine;

public class ShieldVisualController : MonoBehaviour
{
	public bool debugging;

	private float initTime;

	private float endTime;

	public float timeToSlowBlink = 4f;

	public float timeBetweenBlinkS = 1.2f;

	public float timeBetweenBlinkF = 0.3f;

	private float alphaMax = 0.3019608f;

	public MeshRenderer rend;

	private Color col;

	private bool inited;

	private void Start()
	{
		if (debugging)
		{
			Init(6f);
		}
	}

	public void Init(float end)
	{
		initTime = Time.time;
		endTime = end;
		col = rend.material.GetColor("_Color");
		inited = true;
	}

	private void Update()
	{
		if (!inited)
		{
			return;
		}
		if (debugging && Time.time >= initTime + endTime)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		float num = -1f;
		float t = Mathf.Clamp((Time.time - initTime) / endTime, 0f, 1f);
		if (Time.time > initTime + endTime - timeToSlowBlink)
		{
			num = Mathf.Lerp(timeBetweenBlinkS, timeBetweenBlinkF, t);
		}
		if (!(num < 0f))
		{
			float f = (Time.time - initTime) * ((float)Math.PI / num);
			float num2 = Mathf.Sin(f) * alphaMax;
			num2 = ((!(num2 < 0f)) ? num2 : (0f - num2));
			col.a = num2;
			rend.material.SetColor("_Color", col);
		}
	}
}
