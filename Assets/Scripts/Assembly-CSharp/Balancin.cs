using UnityEngine;

public class Balancin : MonoBehaviour
{
	private GameObject player;

	private void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player");
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = base.transform.parent.transform.Find("CubeValancin");
			Vector2 a = new Vector2(base.transform.parent.position.x, base.transform.parent.position.z);
			Vector2 b = new Vector2(player.transform.position.x, player.transform.position.z);
			float num = Vector2.Distance(a, b);
			float num2 = ((!(other.transform.localPosition.x > 0f)) ? 1f : (-1f));
			float z = num * 10f / 10f * num2;
			Vector3 eulerAngles = base.transform.parent.transform.rotation.eulerAngles;
			eulerAngles.z = z;
			other.transform.localScale = base.transform.localScale;
			base.transform.parent.transform.rotation = Quaternion.Euler(eulerAngles);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.localScale = Vector3.one;
			other.transform.parent = null;
		}
	}
}
