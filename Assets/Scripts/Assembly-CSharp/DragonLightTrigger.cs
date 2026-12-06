using UnityEngine;

public class DragonLightTrigger : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Enemy" && PrototypeHelper.IsEnemy(other.gameObject))
		{
			base.transform.parent.parent.GetComponent<DragonLightRay>().OnFlameEnemy(other);
			return;
		}
		if (other.tag == "Boxes")
		{
			base.transform.parent.parent.GetComponent<DragonLightRay>().OnFlameBoxes(other);
			return;
		}
		DestroyableObject component = other.GetComponent<DestroyableObject>();
		if ((bool)component)
		{
			base.transform.parent.parent.GetComponent<DragonLightRay>().OnLightDestroyableElement(component);
		}
	}
}
