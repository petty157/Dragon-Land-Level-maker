using UnityEngine;

public class IPadNavigationUI : MonoBehaviour
{
	protected enum PressTypeButton
	{
		UP = 0,
		DOWN = 1,
		RIGHT = 2,
		LEFT = 3
	}

	public CursorUI cursor;

	public HighlightButtonController highlightController;

	[HideInInspector]
	public GameObject focusObject;

	public virtual void LockPress()
	{
	}

	public virtual void UnlockPress()
	{
	}

	public virtual void LockMovement()
	{
	}

	public virtual void UnlockMovement()
	{
	}

	public virtual void FocusForTutorial(GameObject butGO)
	{
	}

	public virtual void SetDragonFocus(GameObject focus)
	{
	}

	public virtual void AddCustomNavigationButton(string nameButton)
	{
	}

	public virtual void LoadDefaultConfig()
	{
	}

	public virtual void LoadElementInScrollView(UIButton button, string next, string previous, bool isVertical, bool focusable)
	{
	}

	public virtual void ForceFocusButton(string button)
	{
	}

	public virtual void ReloadNavigationScreen(string nameScreen)
	{
	}

	public virtual void ReloadFocus()
	{
	}

	public virtual void LoadPopUp(string namePopUp, bool savePreviousState = true)
	{
	}

	public virtual void UnLoadPopUp()
	{
	}

	public virtual void ResetFocus()
	{
	}

	public virtual void DisableFocus()
	{
	}

	public virtual void LooseFocus()
	{
	}

	public virtual void Focus(UIButton button)
	{
	}
}
