using UnityEngine;

public class DragonFireTrigger : MonoBehaviour
{
	private void Update()
	{
		Vector3 position = base.transform.position;
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		position.y = base.transform.parent.parent.position.y;
		eulerAngles.x = 0f;
		eulerAngles.z = 0f;
		base.transform.position = position;
		base.transform.rotation = Quaternion.Euler(eulerAngles);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag("Enemy") && PrototypeHelper.IsEnemy(other.gameObject) && !other.GetComponent<IEnemy>().IsDead())
		{
			base.transform.parent.parent.GetComponent<DragonFireball>().OnFlameEnemy(other);
			return;
		}
		if (other.tag == "Boxes")
		{
			base.transform.parent.parent.GetComponent<DragonFireball>().OnFlameBoxes(other);
			return;
		}
		DestroyableObject component = other.GetComponent<DestroyableObject>();
		if ((bool)component)
		{
			base.transform.parent.parent.GetComponent<DragonFireball>().OnFlameDestroyableElement(component);
		}
	}
}
