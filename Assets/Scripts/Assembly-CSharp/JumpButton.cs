public class JumpButton : CircleButtonExtended
{
	public override void ButtonTouchDown()
	{
		if (!(IGameController.IGCInstance != null))
		{
			return;
		}
		JoystickController joystickControllerRef = IGameController.IGCInstance.JoystickControllerRef;
		if ((bool)joystickControllerRef)
		{
			DragonCharacterController player = joystickControllerRef.GetPlayer();
			if ((bool)player)
			{
				player.DragonMovementController.Jump();
			}
		}
	}
}
