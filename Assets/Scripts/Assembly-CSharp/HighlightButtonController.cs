using UnityEngine;

public class HighlightButtonController : MonoBehaviour
{
	public GameObject HightLightCard;

	public GameObject HightLightButtonSmall;

	public GameObject HightLightButtomMedium;

	public GameObject HightLightButtonNode;

	private UIButton focusButton;

	private TypeHightLightEnum _currentType;

	public TypeHightLightEnum TypeHightLight
	{
		get
		{
			return _currentType;
		}
	}

	private void Start()
	{
		DisableHighlights();
	}

	public void CheckIsConnectedGamePad()
	{
		if ((bool)focusButton && !ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			focusButton = null;
			DisableHighlights();
		}
	}

	public void DisableHighlights()
	{
		HightLightCard.gameObject.SetActive(false);
		HightLightButtomMedium.gameObject.SetActive(false);
		HightLightButtonSmall.gameObject.SetActive(false);
		HightLightButtonNode.gameObject.SetActive(false);
	}

	public void ReloadHightLight(TypeHightLightEnum type, UIButton button, float scaleFactor)
	{
		DisableHighlights();
		focusButton = button;
		_currentType = type;
		UIWidget uIWidget = null;
		switch (type)
		{
		case TypeHightLightEnum.CARD:
			HightLightCard.gameObject.SetActive(true);
			uIWidget = HightLightCard.GetComponent<UIWidget>();
			uIWidget.width = (int)((float)button.GetComponent<UIWidget>().width * scaleFactor);
			uIWidget.height = (int)((float)button.GetComponent<UIWidget>().height * scaleFactor);
			base.transform.ChangeLayerAndChildrens(button.gameObject.layer);
			break;
		case TypeHightLightEnum.MEDIUM_BUTTON:
			HightLightButtomMedium.gameObject.SetActive(true);
			uIWidget = HightLightButtomMedium.GetComponent<UIWidget>();
			uIWidget.width = (int)((float)button.GetComponent<UIWidget>().width * scaleFactor);
			uIWidget.height = (int)((float)button.GetComponent<UIWidget>().height * scaleFactor);
			base.transform.ChangeLayerAndChildrens(button.gameObject.layer);
			break;
		case TypeHightLightEnum.SMALL_BUTTON:
			HightLightButtonSmall.gameObject.SetActive(true);
			uIWidget = HightLightButtonSmall.GetComponent<UIWidget>();
			uIWidget.width = (int)((float)button.GetComponent<UIWidget>().width * scaleFactor);
			uIWidget.height = (int)((float)button.GetComponent<UIWidget>().height * scaleFactor);
			base.transform.ChangeLayerAndChildrens(button.gameObject.layer);
			break;
		case TypeHightLightEnum.NODE:
			HightLightButtonNode.gameObject.SetActive(true);
			uIWidget = HightLightButtonNode.GetComponent<UIWidget>();
			uIWidget.width = (int)((float)button.GetComponent<UIWidget>().width * scaleFactor);
			uIWidget.height = (int)((float)button.GetComponent<UIWidget>().height * scaleFactor);
			base.transform.ChangeLayerAndChildrens(button.gameObject.layer);
			break;
		}
	}

	private void UpdateHightLight()
	{
		if ((bool)focusButton && _currentType != TypeHightLightEnum.NO_HIGHLIGHT)
		{
			switch (_currentType)
			{
			case TypeHightLightEnum.CARD:
				HightLightCard.gameObject.transform.position = focusButton.transform.position;
				break;
			case TypeHightLightEnum.MEDIUM_BUTTON:
				HightLightButtomMedium.gameObject.transform.position = focusButton.transform.position;
				break;
			case TypeHightLightEnum.SMALL_BUTTON:
				HightLightButtonSmall.gameObject.transform.position = focusButton.transform.position;
				break;
			case TypeHightLightEnum.NODE:
				HightLightButtonNode.gameObject.transform.position = focusButton.transform.position;
				break;
			}
		}
	}

	private void Update()
	{
		UpdateHightLight();
	}
}
