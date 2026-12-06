using UnityEngine;

public class StartDoubleJumpTutorial : MonoBehaviour
{
	public TutorialDoubleJumpController tutorial;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && (bool)tutorial)
		{
			tutorial.StartTutorial();
		}
	}
}
