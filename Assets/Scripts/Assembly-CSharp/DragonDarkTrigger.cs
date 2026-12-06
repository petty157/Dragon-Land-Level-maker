using UnityEngine;

public class DragonDarkTrigger : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Enemy" && PrototypeHelper.IsEnemy(other.gameObject) && !other.GetComponent<IEnemy>().IsDead())
		{
			base.transform.parent.parent.GetComponent<DragonDarkBreath>().OnFlameEnemy(other);
			return;
		}
		if (other.tag == "Boxes")
		{
			base.transform.parent.parent.GetComponent<DragonDarkBreath>().OnFlameBoxes(other);
			return;
		}
		DestroyableObject component = other.GetComponent<DestroyableObject>();
		if ((bool)component)
		{
			base.transform.parent.parent.GetComponent<DragonDarkBreath>().OnDarkDestroyableElement(component);
		}
	}
}
