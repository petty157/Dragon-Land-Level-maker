using UnityEngine;

public class DestroyableObject : MonoBehaviour
{
	public Egg Element;

	public void OnHit(GameObject target)
	{
		Element.OnHit(target);
	}
}
