using UnityEngine;

public class ArizonaBossCrestaTuning : MonoBehaviour
{
	public Material Mat;

	public Color From;

	public Color To;

	public float Speed = 2f;

	private float _time;

	private void Update()
	{
		_time += Time.deltaTime;
		Color color = Color.Lerp(From, To, 0.5f * (1f + Mathf.Sin(_time * Speed)));
		Mat.SetColor("_ColorLow", color);
	}
}
