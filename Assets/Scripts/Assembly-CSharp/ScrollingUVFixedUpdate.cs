using UnityEngine;

public class ScrollingUVFixedUpdate : MonoBehaviour
{
	public int materialIndex;

	private Vector2 uvAnimationRate = new Vector2(0f, 0.368f);

	public string textureName = "_MainTex";

	[HideInInspector]
	public float multiplier = 1f;

	private Vector2 uvOffset = Vector2.zero;

	private void Update()
	{
		uvOffset += uvAnimationRate * multiplier * Time.deltaTime;
		if (uvOffset.y >= 1f)
		{
			uvOffset.y -= 1f;
		}
		if (GetComponent<Renderer>().enabled)
		{
			GetComponent<Renderer>().materials[materialIndex].SetTextureOffset(textureName, uvOffset);
		}
	}
}
