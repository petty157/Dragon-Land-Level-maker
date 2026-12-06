using UnityEngine;

public class AnalyticsAutomaticHelper : MonoBehaviour
{
	private void OnDrawGizmos()
	{
		Vector3 position = base.transform.position;
		for (int i = 0; i < 100; i++)
		{
			position += Random.Range(-20, 20) * base.transform.right;
			position += Random.Range(-20, 20) * base.transform.forward;
			Debug.Log("La posicion es S5X" + Mathf.RoundToInt(position.x / 5f) + "Y" + Mathf.RoundToInt(position.y / 5f) + "Z" + Mathf.RoundToInt(position.z / 5f));
		}
	}
}
