using UnityEngine;

public class UIParentController : MonoBehaviour
{
	public TYPE_UI_PARENT type;

	public GameObject backgroundPopup;

	private void Awake()
	{
		UIController instance = UIController.Instance;
		if (type == TYPE_UI_PARENT.POPUP)
		{
			instance.popupParent = base.gameObject;
			instance.popupTouchBackground = backgroundPopup;
		}
		else
		{
			instance.sceneParent = base.gameObject;
		}
	}
}
