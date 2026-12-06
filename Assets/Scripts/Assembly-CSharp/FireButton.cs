using UnityEngine;

public class FireButton : CircleButtonExtended
{
	public override void ButtonTouchDown()
	{
		DragonCharacterController player = Object.FindObjectOfType<JoystickController>().GetPlayer();
		if ((bool)player)
		{
			player.GetComponent<PowerUpsDragonController>().Attack();
		}
	}
}
