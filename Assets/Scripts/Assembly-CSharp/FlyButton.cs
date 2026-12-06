using UnityEngine;

public class FlyButton : CircleButtonExtended
{
	public override void ButtonTouchDown()
	{
		DragonCharacterController player = Object.FindObjectOfType<JoystickController>().GetPlayer();
		if ((bool)player)
		{
			player.DragonMovementController.TriggerSpecialAbility();
		}
	}
}
