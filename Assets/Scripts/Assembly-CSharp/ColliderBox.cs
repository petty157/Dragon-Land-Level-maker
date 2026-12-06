using UnityEngine;

public class ColliderBox : MonoBehaviour
{
	private const int DRAGON_EARTH = 1;

	private bool _firstEnter = true;

	private void OnTriggerStay(Collider collider)
	{
		if (!_firstEnter || !collider.CompareTag("Player"))
		{
			return;
		}
		DragonData dragonById = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
		if (dragonById.Id != 1 || !CanDestroyBox(collider))
		{
			return;
		}
		Box[] componentsInChildren = base.transform.parent.GetComponentsInChildren<Box>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].IdBox != Box.TypeBox.Blocked)
			{
				_firstEnter = false;
				componentsInChildren[i].OnHitPlayer(false);
				break;
			}
		}
	}

	private bool CanDestroyBox(Collider collider)
	{
		return base.transform.parent != null && (bool)collider.GetComponent<SpecialPropertiesDragonEarth>() && collider.GetComponent<SpecialPropertiesDragonEarth>().CanDestroyObject();
	}
}
