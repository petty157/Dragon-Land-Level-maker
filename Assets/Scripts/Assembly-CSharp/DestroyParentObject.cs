using UnityEngine;

public class DestroyParentObject : MonoBehaviour
{
	private void Awake()
	{
		Transform parent = base.transform.parent;
		while (base.transform.childCount > 0)
		{
			base.transform.GetChild(0).SetParent(parent);
		}
		Object.Destroy(base.gameObject);
	}
}
