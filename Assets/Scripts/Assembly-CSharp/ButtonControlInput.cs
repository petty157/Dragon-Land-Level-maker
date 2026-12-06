using System;
using System.Collections.Generic;

public class ButtonControlInput
{
	private string _axeName;

	private List<IControlInput> _aditionalInputChanels;

	public bool Pressed
	{
		get
		{
			return cInput.GetButton(_axeName) || _aditionalInputChanels.Exists((IControlInput c) => c.Pressed);
		}
	}

	public bool JustPressed
	{
		get
		{
			return cInput.GetButtonDown(_axeName) || _aditionalInputChanels.Exists((IControlInput c) => c.JustPressed);
		}
	}

	public bool JustReleased
	{
		get
		{
			return cInput.GetButtonUp(_axeName) || _aditionalInputChanels.Exists((IControlInput c) => c.JustReleased);
		}
	}

	public event Action EventJustPressed = delegate
	{
	};

	public event Action EventJustReleased = delegate
	{
	};

	public ButtonControlInput(string axeName)
	{
		_axeName = axeName;
		_aditionalInputChanels = new List<IControlInput>();
	}

	public void Update()
	{
		if (JustPressed)
		{
			this.EventJustPressed();
		}
		if (JustReleased)
		{
			this.EventJustReleased();
		}
	}

	public void AddAditionalInputChannel(IControlInput inputChannel)
	{
		_aditionalInputChanels.Add(inputChannel);
	}

	public void RemoveAditionalInputChannel(IControlInput inputChannel)
	{
		if (_aditionalInputChanels.Contains(inputChannel))
		{
			_aditionalInputChanels.Remove(inputChannel);
		}
	}
}
