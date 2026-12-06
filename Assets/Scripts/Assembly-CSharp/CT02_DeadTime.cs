using UnityEngine;

public class CT02_DeadTime : MonoBehaviour
{
	public float deadTime;

	private void Awake()
	{
		if (deadTime > 0f)
		{
			Object.Destroy(base.gameObject, deadTime);
		}
	}
}
