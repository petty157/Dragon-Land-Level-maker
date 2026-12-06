using UnityEngine;

public class PodiumCreator : MonoBehaviour
{
	public GameObject SilverMedalLocator;

	public GameObject BronzeMedalLocator;

	public GameObject GoldMedalLocator;

	public GameObject WoodMedalLocator;

	public GameObject Box;

	private void Start()
	{
		Object.Instantiate(Resources.Load("MultiplayerEndUI"));
	}
}
