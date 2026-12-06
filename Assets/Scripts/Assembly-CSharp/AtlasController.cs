using UnityEngine;

public class AtlasController : MonoBehaviour
{
	private const string mapAtlas = "MapAtlas";

	private const string mapAtlasHDPath = "AndroidHDAtlas/MapAtlasHD";

	private static AtlasController _instance;

	private UIAtlas hdMapAtlas;

	public bool needAtlasHD;

	private bool first = true;

	public static AtlasController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindObjectOfType<AtlasController>();
			}
			return _instance;
		}
	}

	public void ChangeAtlasIfNeeded(UISprite sprite)
	{
		SetIfNeed(sprite, hdMapAtlas, "MapAtlas", "AndroidHDAtlas/MapAtlasHD");
	}

	private void SetIfNeed(UISprite sprite, UIAtlas atlas, string nameAtlas, string pathAtlasHD)
	{
		if (first && GameData.IsValid)
		{
			first = false;
			needAtlasHD = Application.platform.Equals(RuntimePlatform.Android) && RenderData.IsUltraTablet;
		}
		if (GameData.IsValid && (!GameData.IsValid || needAtlasHD) && (!(sprite.atlas != null) || !(sprite.atlas.name != nameAtlas)))
		{
			if (!atlas)
			{
				atlas = (Resources.Load(pathAtlasHD) as GameObject).GetComponent<UIAtlas>();
			}
			sprite.atlas = atlas;
		}
	}
}
