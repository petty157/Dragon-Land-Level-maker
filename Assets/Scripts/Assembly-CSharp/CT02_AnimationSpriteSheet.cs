using UnityEngine;

public class CT02_AnimationSpriteSheet : MonoBehaviour
{
	public int uvX = 4;

	public int uvY = 2;

	public float fps = 24f;

	private void Update()
	{
		int num = (int)(Time.time * fps);
		num %= uvX * uvY;
		Vector2 scale = new Vector2(1f / (float)uvX, 1f / (float)uvY);
		int num2 = num % uvX;
		int num3 = num / uvX;
		Vector2 offset = new Vector2((float)num2 * scale.x, 1f - scale.y - (float)num3 * scale.y);
		GetComponent<Renderer>().material.SetTextureOffset("_MainTex", offset);
		GetComponent<Renderer>().material.SetTextureScale("_MainTex", scale);
	}
}
