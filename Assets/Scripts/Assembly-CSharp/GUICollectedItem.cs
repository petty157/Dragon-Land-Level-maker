using UnityEngine;

public class GUICollectedItem : MonoBehaviour
{
	private void Update()
	{
		base.transform.localPosition += Vector3.up * Time.deltaTime * 150f;
	}

	public void onDestroyLabel()
	{
		Object.Destroy(base.gameObject);
	}
}
