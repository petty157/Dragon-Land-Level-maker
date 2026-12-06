using System.Collections.Generic;
using UnityEngine;

public class SkinEffect : AssetReferenceComponent
{
	public int ForceSkinId = -1;

	private Renderer[] _renderers;

	public int DragonID;

	private bool _skinApplied;

	private Material _skinMaterial;

	private int _skinId = -1;

	public bool LoadDefaultShader;

	private bool _destroyEyes;

	private void Awake()
	{
		if (DragonID == 5 && gameObject.name.Contains("GUI") && GetComponent<CreatureBlink>() == null)
			gameObject.AddComponent<CreatureBlink>();
		PrefabReferenceComponent componentInChildren = GetComponentInChildren<PrefabReferenceComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.PrefabInstantiateEvent += OnPrefabLoaded;
		}
	}

	private void Start()
	{
		DragonCharacterController component = GetComponent<DragonCharacterController>();
		if (component == null || component.IsLocalPlayer)
		{
			if (UserState.Instance.IsDragonOwned(DragonID) && ForceSkinId == -1)
			{
				if (!_skinApplied && _skinMaterial == null)
				{
					ApplySkin(UserState.Instance.GetSkin(DragonID), 5);
				}
			}
			else if (!_skinApplied)
			{
				ApplySkin(DragonID, Mathf.Max(0, ForceSkinId));
			}
		}
		else if (component.DragonPhotonView != null)
		{
			int playerID = component.playerID;
			int dragonId = NetworkGameInfo.Instance.Dragons[playerID];
			int skinId = NetworkGameInfo.Instance.Skins[playerID];
			PrefabReferenceComponent componentInChildren = GetComponentInChildren<PrefabReferenceComponent>();
			if (componentInChildren != null && componentInChildren.IsDefaultPrefabLoaded)
			{
				DragonPrefabReferenceHelper.SetupDefaultDragon(ref dragonId, ref skinId);
			}
			if (!component.DragonPhotonView.isMine && !component.IsBot)
			{
				ApplySkin(dragonId, skinId);
			}
			else if (component.IsBot)
			{
				ApplySkin(dragonId, skinId);
			}
		}
	}

	private void LoadRenderers()
	{
		List<Renderer> list = new List<Renderer>();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Renderer r = componentsInChildren[i];
			if (r == null) continue;
			if (r.GetComponent<SpriteSheetAnimation>() == null &&
			    r.GetComponent<ParticleSystem>() == null &&
			    !r.name.Contains("Shield"))
			{
				list.Add(r);
			}
		}
		_renderers = list.ToArray();
	}

	public void ApplySkinUniqueID(int uniqueID, int priority = 1)
	{
		if (GameData.Instance == null) return;
		SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(uniqueID);
		ApplySkin(dragonSkinsByUniqueSkinId, priority);
	}

	public void ApplySkin(int dragonID, int selectedSkin, int priority = 1)
	{
		if (GameData.Instance == null) return;
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonID, selectedSkin);
		ApplySkin(dragonSkinByDragonIdAndSkinId, priority);
	}

	private void ApplySkin(SkinsDragon skin, int priority)
	{
		if (skin != null)
		{
			string texName = skin.Texture;
			if (texName == "CHR_Metal_Gold" || texName == "ctr_metal_sml")
			{
				LoadDefaultShader = true;
			}
			_skinMaterial = CreateMaterial(skin, priority);
			ApplySkinToRenderers();
			PowerUpsDragonController component = base.gameObject.GetComponent<PowerUpsDragonController>();
			if ((bool)component)
			{
				component.LoadMaterial();
			}
		}
	}

    private Material CreateMaterial(SkinsDragon skin, int priority)
    {
        if (_skinId.Equals(skin.SkinID)) return _skinMaterial;
        string shaderName = !LoadDefaultShader ? skin.Shader : skin.SecondaryShader;
        Shader shader = DL_RuntimeVisualFix.GetShader(shaderName);
        if (shader == null)
        {
            Debug.LogError("[SkinEffect] Original skin shader is unavailable: " + shaderName);
            return null;
        }
        _skinId = skin.SkinID;
        Material material = new Material(shader);
        material.name = skin.Texture + "_Material";
        if (material.HasProperty("_Color")) material.color = Color.black;
        Object asset = GetAssetOrDownload(skin.Texture, true, priority);
        if (asset == null) asset = Resources.Load(skin.Texture);
        if (asset != null)
        {
            if (material.HasProperty("_Color")) material.color = Color.white;
            if (!LoadDefaultShader) material.SetTexture("_DF", asset as Texture);
            else material.mainTexture = asset as Texture;
            DispatchAssetLoaded();
        }
        if (!string.IsNullOrEmpty(skin.SecondaryTexture))
        {
            string property = !LoadDefaultShader ? "_NDIS" : "_MatCap";
            material.SetTexture(property, Resources.Load(skin.SecondaryTexture) as Texture);
        }
        if (!LoadDefaultShader)
        {
            // Zero is an authored value, not a signal to fabricate a default.
            material.SetFloat("_Overbright", skin.OverBright);
            material.SetFloat("_ReflectionAmount", skin.ReflectionAmount);
        }
        return material;
    }

    public override void OnAssetLoaded(Object loadedAsset)
    {
        base.OnAssetLoaded(loadedAsset);
        if (loadedAsset != null && _skinMaterial != null)
        {
            if (!LoadDefaultShader) _skinMaterial.SetTexture("_DF", loadedAsset as Texture);
            else _skinMaterial.mainTexture = loadedAsset as Texture;
            if (_skinMaterial.HasProperty("_Color")) _skinMaterial.color = Color.white;
        }
        ApplySkinToRenderers();
    }
	private void ApplySkinToRenderers()
	{
		if (_skinMaterial == null)
		{
			return;
		}
		if (_renderers == null || _renderers.Length.Equals(0) || (_renderers.Length == 1 && _renderers[0].material != null && _renderers[0].material.name.Contains("Stencil")))
		{
			LoadRenderers();
		}
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderers[i] != null && (!_renderers[i].material || !_renderers[i].material.name.Contains("Stencil")))
			{
				_renderers[i].material = _skinMaterial;
			}
		}
		_skinApplied = true;
		if (!LoadDefaultShader && !_destroyEyes)
		{
			_destroyEyes = true;
			CreatureBlink component = GetComponent<CreatureBlink>();
			if ((bool)component)
			{
				component.DestroyEyes();
			}
		}
		Apk03SettingsRuntime.TryApplyCustomFireFromSkinEffect(this);
	}

	private void OnPrefabLoaded()
	{
		ApplySkinToRenderers();
	}
}
