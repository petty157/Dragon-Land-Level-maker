using UnityEngine;

public class CheckObjectsCallStack : MonoBehaviour
{
	private void OnEnable()
	{
		Debug.Log("ENABLE: " + base.gameObject.name, this);
	}

	private void OnDisable()
	{
		Debug.Log("DISABLE: " + base.gameObject.name, this);
	}

	private void OnDestroy()
	{
		Debug.Log("Destroy: " + base.transform.parent.name);
		Debug.Log("DESTROY: " + base.gameObject.name, this);
	}
}
