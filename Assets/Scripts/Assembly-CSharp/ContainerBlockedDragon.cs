using UnityEngine;

public class ContainerBlockedDragon : MonoBehaviour
{
	private int _idDragon;

	private Quaternion _rotation;

	public int IDDragonUnlocked
	{
		get
		{
			return _idDragon;
		}
		set
		{
			_idDragon = value;
		}
	}

	public Quaternion Rotation
	{
		get
		{
			return _rotation;
		}
		set
		{
			_rotation = value;
		}
	}

	private void Start()
	{
		DragonData dragonById = GameData.Instance.GetDragonById(_idDragon);
		GameObject gameObject = Object.Instantiate(ResourcesEx.Load(dragonById.PrefabGUIName)) as GameObject;
		GameObject gameObject2 = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CageDragon", ResourcesFolderPathHelper.GAME_MODES))) as GameObject;
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
		gameObject2.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
		gameObject.transform.parent = base.transform.GetChild(0);
		gameObject2.transform.parent = base.transform.GetChild(0);
		gameObject.transform.localScale = Vector3.one * 20f;
		gameObject2.transform.localScale = Vector3.one * 15f + Vector3.up * 5f;
		gameObject.transform.localPosition = new Vector3(0f, 9.75f, -4.9f);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = _rotation;
		gameObject2.transform.localRotation = _rotation;
	}
}
