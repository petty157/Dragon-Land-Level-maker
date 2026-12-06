using System;
using UnityEngine;

public class ContainerSelectSkin : MonoBehaviour
{
	public Transform containerDragon;

	public GameObject highlighted;

	public GameObject backGroundContainerGold;

	public GameObject Button;

	public GameObject WidgetLabel;

	public UILabel nameSkin;

	public UILabel buttonLabel;

	public UILabel gotoshopLabel;

	public GameObject tooltipGameObject;

	public GameObject loadingSprite;

	private GameObject _dragon;

	private float _deltaTime;

	private bool _isInverse;

	private float _maxTime = 0.5f;

	[HideInInspector]
	public int _idDragon;

	[HideInInspector]
	public int _idDragonSkin;

	public int SkinId { get; set; }

	public int IdDragon { get; set; }

	public string NameDragon { get; set; }

	public event EventHandler<OnChangeSkin> EventChangeSkin;

	private void Start()
	{
		GameObject dragon = UnityEngine.Object.Instantiate(ResourcesEx.Load(NameDragon)) as GameObject;
		_dragon = dragon;
		_dragon.transform.localScale = Vector3.one * 0.39f;
		_dragon.transform.localRotation = containerDragon.transform.rotation;
		SkinEffect component = _dragon.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.ApplySkin(IdDragon, SkinId);
			if (!component.IsAssetLoaded)
			{
				loadingSprite.SetActive(true);
				component.AssetLoadedEvent += SkinLoaded;
			}
		}
		_idDragon = IdDragon;
		_idDragonSkin = SkinId;
		_dragon.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
		tooltipGameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel6"));
		nameSkin.SetKey(GameData.Instance.GetDragonSkinsByDragonId(IdDragon)[SkinId].Name);
		if (SkinId == UserState.Instance.GetDragonOwnedById(IdDragon).SelectedSkin)
		{
			highlighted.SetActive(true);
			backGroundContainerGold.SetActive(true);
		}
		if (!UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(IdDragon), SkinId))
		{
			WidgetLabel.SetActive(true);
			Button.SetActive(false);
		}
		buttonLabel.SetKey("Use");
		gotoshopLabel.SetKey("UnlockFirstInShop");
	}

	private void SkinLoaded()
	{
		loadingSprite.SetActive(false);
	}

	public void ChangeSkin()
	{
		if (UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(IdDragon), SkinId))
		{
			this.EventChangeSkin(this, new OnChangeSkin(this));
		}
	}

	private void Update()
	{
		if (highlighted.activeSelf)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime > _maxTime)
			{
				_deltaTime = 0f;
				_isInverse = !_isInverse;
			}
			if (_isInverse)
			{
				highlighted.GetComponent<UISprite>().alpha = Mathf.Lerp(1f, 0f, _deltaTime / _maxTime);
			}
			else
			{
				highlighted.GetComponent<UISprite>().alpha = Mathf.Lerp(0f, 1f, _deltaTime / _maxTime);
			}
		}
	}

	private void LateUpdate()
	{
		if ((bool)_dragon)
		{
			Vector3 position = containerDragon.transform.position;
			_dragon.transform.position = position;
		}
	}

	private void OnDestroy()
	{
		if ((bool)_dragon)
		{
			UnityEngine.Object.Destroy(_dragon);
		}
	}
}
