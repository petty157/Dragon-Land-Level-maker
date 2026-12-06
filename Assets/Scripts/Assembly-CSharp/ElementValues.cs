using System;
using UnityEngine;

[Serializable]
public class ElementValues
{
	[SerializeField]
	public IElementPosition _element;

	[SerializeField]
	public GameObject _gameObject;

	[SerializeField]
	public VirtualPosition _position;

	public ElementValues()
	{
		_element = null;
		_gameObject = null;
		_position = null;
	}

	public ElementValues(IElementPosition element, GameObject gameObject, VirtualPosition position)
	{
		_element = element;
		_gameObject = gameObject;
		_position = position;
	}
}
