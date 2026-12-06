using System.Collections.Generic;

public class ContainerGamePadData
{
	public class ButtonData
	{
		public string IdButton { get; private set; }

		public string KeyButton { get; private set; }

		public string SecondaryKeyButton { get; private set; }

		public bool IsJoystick { get; private set; }

		public ButtonData(string idButton, string keyButton, string secondaryKeyButton, bool isJoystick)
		{
			IdButton = idButton;
			KeyButton = keyButton;
			SecondaryKeyButton = secondaryKeyButton;
			IsJoystick = isJoystick;
		}
	}

	public Dictionary<string, Dictionary<string, ButtonData>> GamePads = new Dictionary<string, Dictionary<string, ButtonData>>();

	public ContainerGamePadData(Dictionary<string, Dictionary<string, ButtonData>> gamePads)
	{
		GamePads = gamePads;
	}

	public string GetConvertedJoystickStandarName(string name)
	{
		foreach (KeyValuePair<string, Dictionary<string, ButtonData>> gamePad in GamePads)
		{
			if (name.Contains(gamePad.Key))
			{
				return gamePad.Key;
			}
		}
		return name;
	}
}
