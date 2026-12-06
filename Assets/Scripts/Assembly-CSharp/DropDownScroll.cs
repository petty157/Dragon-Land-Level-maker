using System.Collections.Generic;
using UnityEngine;

public class DropDownScroll : MonoBehaviour
{
	public PopUpEffectSettings PopupSettings;

	public GameObject BaseGameObject;

	public UIScrollView View;

	public UIGrid Grid;

	private Transform _selectedTransform;

	private List<ContainerDropDown> dropDownItems = new List<ContainerDropDown>();

	public void CreateChilds()
	{
		View.ResetPosition();
		foreach (KeyValuePair<string, string> supportedLanguages in ServiceLocator.Instance.LocalizationManager.SupportedLanguagesList)
		{
			GameObject gameObject = NGUITools.AddChild(Grid.gameObject, BaseGameObject);
			if (gameObject != null)
			{
				ContainerDropDown component = gameObject.GetComponent<ContainerDropDown>();
				gameObject.name = "Language " + supportedLanguages.Value;
				gameObject.SetActive(true);
				bool flag = supportedLanguages.Value.Equals(ServiceLocator.Instance.LocalizationManager.GetCurrentLanguageLocalized());
				component.Init(supportedLanguages.Value, supportedLanguages.Key, flag, this);
				if (flag)
				{
					_selectedTransform = component.transform;
				}
				dropDownItems.Add(component);
			}
		}
		if (dropDownItems.Count > 0)
		{
			Grid.repositionNow = true;
			Grid.Reposition();
			View.ResetPosition();
			View.RestrictWithinBounds(false);
		}
	}

	public void Highlight(ContainerDropDown containerDropDown)
	{
		foreach (ContainerDropDown dropDownItem in dropDownItems)
		{
			dropDownItem.highlightSprite.gameObject.SetActive(containerDropDown.Key == dropDownItem.Key);
		}
	}

	public void SelectValue(ContainerDropDown containerDropDown)
	{
		PopupSettings.ChangeLanguage(containerDropDown);
	}

	public void DestroyDropDownObjects()
	{
		foreach (ContainerDropDown dropDownItem in dropDownItems)
		{
			Object.Destroy(dropDownItem.gameObject);
		}
		dropDownItems.Clear();
	}

	public void CenterOnSelected()
	{
		if (View.centerOnChild == null)
		{
			View.centerOnChild = Grid.GetComponent<UICenterOnChild>();
		}
		if (View.centerOnChild != null)
		{
			View.centerOnChild.CenterOn(_selectedTransform);
		}
	}
}
