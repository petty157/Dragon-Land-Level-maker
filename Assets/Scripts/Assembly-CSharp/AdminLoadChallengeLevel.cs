using UnityEngine;

public class AdminLoadChallengeLevel : MonoBehaviour
{
	public string SceneName;

	private void Update()
	{
		GameObject gameObject = GameObject.Find("MICROLEVEL_" + SceneName);
		if (gameObject != null)
		{
			gameObject.transform.GetChild(0).gameObject.SetActive(true);
			Object.Destroy(base.gameObject);
		}
	}
}
