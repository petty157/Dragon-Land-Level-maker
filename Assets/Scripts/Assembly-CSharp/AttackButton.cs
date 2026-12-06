using UnityEngine;

public class AttackButton : CircleButtonExtended
{
	public UILabel numUses;

	public override void ButtonTouchDown()
	{
		DragonCharacterController player = Object.FindObjectOfType<JoystickController>().GetPlayer();
		if ((bool)player)
		{
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.ATTACK);
			player.GetComponent<PowerUpsDragonController>().Attack();
		}
	}

	public void UpdateUses(int uses)
	{
		numUses.SetText("x" + uses);
		if (uses <= 0)
		{
			numUses.gameObject.SetActive(false);
		}
	}
}
