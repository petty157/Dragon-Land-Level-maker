using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VisualChain : MonoBehaviour
{
	public GameObject Anchor;

	public EnemyChained Dog;

	public int Links = 5;

	private bool _destroying;

	private List<GameObject> _links;

	private void Start()
	{
		_links = new List<GameObject>();
		for (int i = 0; i < Links; i++)
		{
			_links.Add(Object.Instantiate(Resources.Load("ChainLink")) as GameObject);
		}
		UpdateChainLinkPositions();
	}

	private void Update()
	{
		if (!_destroying)
		{
			UpdateChainLinkPositions();
		}
	}

	private void UpdateChainLinkPositions()
	{
		Vector3 vector = Dog.transform.position - Anchor.transform.position;
		for (int i = 0; i < Links; i++)
		{
			_links[i].transform.position = Anchor.transform.position + vector / Links * i;
		}
	}

	public void DestroyRecursive()
	{
		_destroying = true;
		StartCoroutine(DestroyLinkEvery(0.25f));
	}

	private IEnumerator DestroyLinkEvery(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		int linkCount = _links.Count;
		if (linkCount > 0)
		{
			GameObject link = _links[linkCount - 1];
			_links.RemoveAt(linkCount - 1);
			Object.Destroy(link);
			StartCoroutine(DestroyLinkEvery(seconds));
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}
}
