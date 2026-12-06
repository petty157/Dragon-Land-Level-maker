using UnityEngine;

public class SpringParameters : MonoBehaviour
{
	public Spring.VisualType VType;

	public float FactorJump = 2.92f;

	public float FactorForward = 2f;

	public float WaitToActivateDoubleJump = 0.5f;

	public float ForceImpulseUpEnemyDeath = 50f;

	public float ForceImpulseForwardEnemyDeath = 50f;

	public bool DrawTrajectory = true;

	private void OnDrawGizmos()
	{
		Spring[] componentsInChildren = base.transform.GetComponentsInChildren<Spring>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].FactorJump = FactorJump;
			componentsInChildren[i].DrawGizmo();
		}
	}
}
