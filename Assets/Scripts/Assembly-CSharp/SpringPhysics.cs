using DarkTonic.MasterAudio;
using UnityEngine;

public class SpringPhysics : MonoBehaviour
{
	public PhysicForce Force;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag.Contains("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			component.DragonMovementController.ClearPhysicsForce();
			component.DragonMovementController.AddPhysicForce(new PhysicForce(Force));
			base.transform.parent.GetComponent<Animator>().SetTrigger("trampoline");
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.black;
		Gizmos.DrawLine(base.transform.position, base.transform.position + Force.Force);
	}
}
