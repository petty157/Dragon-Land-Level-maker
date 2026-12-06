using DarkTonic.MasterAudio;
using UnityEngine;

public class UI3DDragonLoader : MonoBehaviour
{
	public GameObject ContainerDragon;

	public GameObject LoadingSprite;

	private GameObject _dragon3D;

	private bool _isPrefabLoaded;

	private bool _isSkinLoaded;

	private int _idDragon;

	private int _idSkin;

	public void ReloadDragon(int id, int skinId, string layer, float scale, float yRot, bool canOverride)
	{
		int idDragon = 0;
		int idSkin = 0;
		if (!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon) || !canOverride)
		{
			idDragon = id;
			idSkin = skinId;
		}
		DragonData dragonById = GameData.Instance.GetDragonById(idDragon);
		_idDragon = idDragon;
		_idSkin = idSkin;
		foreach (Transform item in ContainerDragon.transform)
		{
			Object.Destroy(item.gameObject);
		}
		ContainerDragon.transform.localRotation = Quaternion.identity;
		InitLoading();
		if (dragonById == null)
		{
			Debug.LogError(id + "    is invalid!");
		}
		_dragon3D = Object.Instantiate(ResourcesEx.Load(dragonById.PrefabGUIName)) as GameObject;
		_dragon3D.transform.parent = ContainerDragon.transform;
		_dragon3D.transform.localPosition = Vector3.zero;
		_dragon3D.transform.localScale = new Vector3(scale, scale, scale);
		_dragon3D.transform.localRotation = Quaternion.Euler(Vector3.up * yRot);
		_dragon3D.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer(layer));
		SetupLoadingDragon();
		ShowSKin();
	}

	private void ShowSKin()
	{
		if (_dragon3D != null)
		{
			SkinEffect component = _dragon3D.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.LoadDefaultShader = true;
				component.ApplySkin(_idDragon, _idSkin, 5);
			}
		}
	}

	private void InitLoading()
	{
		_isPrefabLoaded = false;
		_isSkinLoaded = false;
		if (LoadingSprite != null)
		{
			LoadingSprite.SetActive(true);
		}
	}

	private void SetupLoadingDragon()
	{
		if (!(_dragon3D != null))
		{
			return;
		}
		PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(_dragon3D.transform);
		if (componentInChildrenRecursive != null)
		{
			if (componentInChildrenRecursive.IsAssetLoaded)
			{
				PrefabLoaded();
			}
			else
			{
				componentInChildrenRecursive.AssetLoadedEvent += PrefabLoaded;
			}
		}
		SkinEffect component = _dragon3D.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			if (component.IsAssetLoaded)
			{
				SkinLoaded();
			}
			else
			{
				component.AssetLoadedEvent += SkinLoaded;
			}
		}
	}

	private void PrefabLoaded()
	{
		_isPrefabLoaded = true;
		Animator componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<Animator>(_dragon3D.transform);
		if (componentInChildrenRecursive != null)
		{
			componentInChildrenRecursive.updateMode = AnimatorUpdateMode.UnscaledTime;
		}
		EvaluateLoading();
	}

	private void SkinLoaded()
	{
		_isSkinLoaded = true;
		EvaluateLoading();
	}

	private void EvaluateLoading()
	{
		if (_isPrefabLoaded && _isSkinLoaded && LoadingSprite != null)
		{
			LoadingSprite.SetActive(false);
		}
	}

	public void PlayLevelUpAnimation()
	{
		Animator componentInChildren = _dragon3D.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			MasterAudio.PlaySoundAndForget("ANDragonSelected");
			componentInChildren.SetTrigger("LevelUp");
		}
	}
}
