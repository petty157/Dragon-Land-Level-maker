using UnityEngine;

public class BrickSpawner : MonoBehaviour
{
	public int idSpawnPoint;

	private void Start()
	{
		int currentLevel = UserState.Instance.CurrentLevel;
		if (HaveToShow(currentLevel))
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("Brick"), base.transform.position, base.transform.rotation) as GameObject;
			gameObject.GetComponentInChildren<Brick>().idSpawn = idSpawnPoint;
			if (base.transform.parent != null)
			{
				gameObject.transform.parent = base.transform.parent;
			}
		}
		base.gameObject.SetActive(false);
	}

	private bool HaveToShow(int currentLevel)
	{
		return true;
	}
}
