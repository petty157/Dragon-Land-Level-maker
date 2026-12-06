using UnityEngine;

public class CT02_AnimationScrollTexture : MonoBehaviour
{
	public float Speed_X;

	public float Speed_Y;

	private void FixedUpdate()
	{
		float x = Time.time * (0f - Speed_X);
		float y = Time.time * (0f - Speed_Y);
		GetComponent<Renderer>().material.mainTextureOffset = new Vector2(x, y);
	}
}
