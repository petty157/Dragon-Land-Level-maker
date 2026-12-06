using UnityEngine;

public class ElementMovementReward : MonoBehaviour
{
	public float timeDestroy = 0.75f;

	public Vector3 endPoint = Vector3.zero;

	private float _velocity = 7f;

	private float _acceleration;

	private void Start()
	{
		Object.Destroy(base.gameObject, timeDestroy);
	}

	private void Update()
	{
		_acceleration += Time.deltaTime * _velocity * _velocity;
		float y = base.transform.position.y;
		Vector3 position = Vector3.Lerp(base.transform.position, endPoint, 0.1f);
		position.y = y;
		position.y -= _acceleration * Time.deltaTime;
		base.transform.position = position;
	}
}
