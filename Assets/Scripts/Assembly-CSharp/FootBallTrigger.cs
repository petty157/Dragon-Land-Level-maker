using UnityEngine;

public class FootBallTrigger : MonoBehaviour
{
	private const float kImpactForce = 5f;

	private Rigidbody FootballRG;

	private void Start()
	{
		FootballRG = base.transform.parent.GetComponent<Rigidbody>();
	}

	private void OnTriggerStay(Collider other)
	{
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			Vector3 vector = base.transform.position - other.transform.position;
			FootballRG.AddForce(vector.normalized * 5f);
		}
	}
}
