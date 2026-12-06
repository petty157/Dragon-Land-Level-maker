using UnityEngine;

public class BreakableGround : MonoBehaviour
{
	public void DestroyGround()
	{
		base.gameObject.SetActive(false);
	}
}
