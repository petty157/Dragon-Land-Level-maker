using UnityEngine;

public class DragonVisibleInCamera : MonoBehaviour
{
	private void OnBecameInvisible()
	{
		Debug.Log("Dragon invisible");
	}
}
