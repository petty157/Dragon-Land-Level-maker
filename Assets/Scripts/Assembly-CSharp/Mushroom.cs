using UnityEngine;

public class Mushroom : MonoBehaviour
{
	private float _maxTimeAppear = 15f;

	private float _deltaTime;

	private bool _appearing;

	private void Update()
	{
		if (_appearing)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime >= _maxTimeAppear)
			{
				_deltaTime = 0f;
				_appearing = false;
				GetComponent<SphereCollider>().enabled = true;
				GetComponent<MeshRenderer>().enabled = true;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			Object.Instantiate(ResourcesEx.Load("sparkCoin"), base.transform.position, Quaternion.identity);
			_appearing = true;
			GetComponent<SphereCollider>().enabled = false;
			GetComponent<MeshRenderer>().enabled = false;
		}
	}
}
