using UnityEngine;

public class StartTriggerTutorial : MonoBehaviour
{
	public TutorialController tutorial;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && (bool)tutorial)
		{
			tutorial.StartTutorial();
		}
	}
}
