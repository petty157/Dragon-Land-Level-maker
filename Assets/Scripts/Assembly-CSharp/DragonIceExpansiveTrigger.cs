using UnityEngine;

public class DragonIceExpansiveTrigger : MonoBehaviour
{
	private float _MaxSize = 5f;

	private float _startRadius = 0.5f;

	private float _deltaTime;

	private float _maxTime = 0.1f;

	private SphereCollider _sphere;

	private void OnEnable()
	{
		_maxTime = base.transform.parent.parent.GetComponent<DragonIceExpansive>().TimeDisappearParticle;
		_MaxSize = base.transform.parent.parent.GetComponent<DragonIceExpansive>().DistanceToDeath;
		_deltaTime = 0f;
		_sphere = GetComponent<Collider>() as SphereCollider;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Enemy" && PrototypeHelper.IsEnemy(other.gameObject) && !other.GetComponent<IEnemy>().IsDead())
		{
			base.transform.parent.parent.GetComponent<DragonIceExpansiveDeath>().OnFlameEnemy(other);
			return;
		}
		if (other.tag == "Boxes")
		{
			base.transform.parent.parent.GetComponent<DragonIceExpansiveDeath>().OnFlameBoxes(other);
			return;
		}
		DestroyableObject component = other.GetComponent<DestroyableObject>();
		if ((bool)component)
		{
			base.transform.parent.parent.GetComponent<DragonIceExpansiveDeath>().OnIceDestroyableElement(component);
		}
	}

	private void Update()
	{
		_deltaTime += Time.deltaTime;
		if ((bool)_sphere)
		{
			_sphere.radius = Mathf.Lerp(_startRadius, _MaxSize, _deltaTime / _maxTime);
		}
	}
}
