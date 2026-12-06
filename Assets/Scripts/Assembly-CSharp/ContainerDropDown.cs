using UnityEngine;

public class ContainerDropDown : MonoBehaviour
{
	public UILabel label;

	public UISprite highlightSprite;

	private DropDownScroll _baseScroll;

	public string Key { get; private set; }

	public string Value { get; private set; }

	public void Init(string key, string value, bool selected, DropDownScroll baseScroll)
	{
		_baseScroll = baseScroll;
		Key = key;
		Value = value;
		if (label != null)
		{
			label.SetKey(value);
			label.bitmapFont = ServiceLocator.Instance.LocalizationManager.GetLanguageNameFont(key);
			label.SetLocalizedLabel(false);
		}
		highlightSprite.gameObject.SetActive(selected);
	}

	public void OnClick()
	{
		if (_baseScroll != null)
		{
			_baseScroll.Highlight(this);
			_baseScroll.SelectValue(this);
		}
	}
}
