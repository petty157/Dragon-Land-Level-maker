using UnityEngine;

public class WinRaceEffectSprite : MonoBehaviour
{
	public int rotate = 1;

	public float velocity = 60f;

	private void Start()
	{
		Vector3 one = Vector3.one;
		one.x *= rotate;
		iTween.ScaleTo(base.gameObject, one, 2f);
	}

	private void Update()
	{
		base.transform.Rotate(Vector3.forward * -rotate * Time.deltaTime * velocity);
	}
}
