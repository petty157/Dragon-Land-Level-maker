using UnityEngine;

public class SpriteSheetAnimation : MonoBehaviour
{
	private Renderer r;

	public int UVAnimationTileX = 4;

	public int UVAnimationTileY = 4;

	public float FramesPerSecond = 12f;

	public Vector2 Size;

	private void Awake()
	{
		Init();
	}

	private void OnEnable()
	{
		Init();
	}

	private void Start()
	{
		Init();
	}

	public void Init()
	{
		if (UVAnimationTileX <= 0) UVAnimationTileX = 4;
		if (UVAnimationTileY <= 0) UVAnimationTileY = 4;
		Size = new Vector2(1f / (float)UVAnimationTileX, 1f / (float)UVAnimationTileY);
		if (r == null)
		{
			r = GetComponent<Renderer>();
		}
	}

	private void Update()
	{
		if (r == null)
		{
			r = GetComponent<Renderer>();
		}
		if (r == null || r.material == null) return;
		if (Size.x <= 0.0001f || Size.y <= 0.0001f)
		{
			Init();
		}

		int num = (int)(Time.time * FramesPerSecond);
		num %= UVAnimationTileX * UVAnimationTileY;
		int num2 = num % UVAnimationTileX;
		int num3 = num / UVAnimationTileX;
		Vector2 offset = new Vector2((float)num2 * Size.x, 1f - Size.y - (float)num3 * Size.y);
		// Original flame meshes already contain UVs for one atlas tile.
		r.material.SetTextureScale("_MainTex", Vector2.one);
		r.material.SetTextureOffset("_MainTex", offset);
	}
}
