using System;

public class PowerUpDisabledArgs : EventArgs
{
	public PowerUpItem PowerUpRef { get; private set; }

	public PowerUpDisabledArgs(PowerUpItem powerUpRef)
	{
		PowerUpRef = powerUpRef;
	}
}
