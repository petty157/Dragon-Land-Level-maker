using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class Spring : MonoBehaviour
{
	public enum VisualType
	{
		Spring = 0,
		Tornado = 1
	}

	private const float kFactorImpulseUp = 0.05f;

	private const float kFactorImpulseForward = 0.025f;

	public VisualType VType;

	public float FactorJump = 3f;

	public float FactorForward = 4f;

	public float waitToActivateDoubleJump = 0.5f;

	public float ForceImpulseUpEnemyDeath = 50f;

	public float ForceImpulseForwardEnemyDeath = 50f;

	public bool DrawTrajectory = true;

	private void Start()
	{
		SpringParameters componentInParent = base.transform.GetComponentInParent<SpringParameters>();
		if (componentInParent == null && (bool)base.transform.parent)
		{
			componentInParent = base.transform.parent.GetComponentInParent<SpringParameters>();
		}
		if (componentInParent == null && (bool)base.transform.parent && (bool)base.transform.parent.parent)
		{
			componentInParent = base.transform.parent.parent.GetComponentInParent<SpringParameters>();
		}
		if ((bool)componentInParent)
		{
			VType = componentInParent.VType;
			FactorJump = componentInParent.FactorJump;
			FactorForward = componentInParent.FactorForward;
			waitToActivateDoubleJump = componentInParent.WaitToActivateDoubleJump;
			ForceImpulseForwardEnemyDeath = componentInParent.ForceImpulseForwardEnemyDeath * 0.025f;
			ForceImpulseUpEnemyDeath = componentInParent.ForceImpulseUpEnemyDeath * 0.05f;
			DrawTrajectory = componentInParent.DrawTrajectory;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag.Contains("Player"))
		{
			base.transform.parent.GetComponent<Animator>().SetTrigger("trampoline");
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			Vector3 up = Vector3.up;
			if ((bool)base.transform.parent && (bool)base.transform.parent.parent && (bool)base.transform.parent.parent.parent)
			{
				up = base.transform.parent.parent.parent.up;
				up *= FactorJump;
				up.x *= FactorForward * FactorJump;
				up.z *= FactorForward * FactorJump;
			}
			component.DragonMovementController.ResetSpecialAbilities();
			component.GetGamePlayController().SpringJump(up);
			component.GetInputController().IgnoreJump = true;
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			StartCoroutine(DisableForceSpring(proxyPlayer));
			switch (VType)
			{
			case VisualType.Spring:
				MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position);
				break;
			case VisualType.Tornado:
				MasterAudio.PlaySound3DAtVector3AndForget("GPElementTwister", base.transform.position);
				break;
			default:
				MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position);
				break;
			}
		}
		else if (other.tag == "Enemy")
		{
			IEnemy component2 = other.GetComponent<IEnemy>();
			if ((bool)component2 && component2.Tier != IEnemy.EnemyTier.TBOSS)
			{
				base.transform.parent.GetComponent<Animator>().SetTrigger("trampoline");
				component2.AddForceBySpring(base.transform.parent.parent.parent.up * ForceImpulseUpEnemyDeath + other.transform.forward * ForceImpulseForwardEnemyDeath);
				MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position);
			}
		}
	}

	private IEnumerator DieEnemy(IEnemy enemy)
	{
		yield return new WaitForSeconds(1f);
		enemy.InstantDeath();
	}

	private IEnumerator DisableForceSpring(ProxyPlayer player)
	{
		yield return new WaitForSeconds(waitToActivateDoubleJump);
		if (player != null && player.GetDragon() != null && player.GetDragon().GetInputController() != null)
		{
			player.GetDragon().GetInputController().IgnoreJump = false;
		}
	}

	public void DrawGizmo()
	{
		OnDrawGizmos();
	}

	private void OnDrawGizmos()
	{
		if (!DrawTrajectory)
		{
			return;
		}
		Vector3 vector = base.transform.position;
		Vector3 vector2 = base.transform.position;
		float num = FactorJump * 1.75f;
		int num2 = 0;
		while (num >= 0f)
		{
			num += -4f * Time.fixedDeltaTime;
			Vector3 up = Vector3.up;
			if ((bool)base.transform.parent && (bool)base.transform.parent.parent && (bool)base.transform.parent.parent.parent)
			{
				up = base.transform.parent.parent.parent.up;
			}
			if (base.transform.childCount > 0)
			{
				up = base.transform.GetChild(0).up;
			}
			Vector3 vector3 = vector + num * 7f * up * Time.fixedDeltaTime;
			if (num2 % 5 == 0 || vector3.y <= 0f)
			{
				Gizmos.DrawLine(vector2, vector3);
				vector2 = vector3;
			}
			vector = vector3;
			num2++;
		}
	}
}
