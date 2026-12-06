using UnityEngine;

public class TutorialArrowHelper : MonoBehaviour
{
	public string nameElementToPoint = string.Empty;

	private UIRoot r;

	private GameObject toolFake;

	private GameObject elementToPoint;

	private void Start()
	{
		r = GetRoot(base.transform);
		toolFake = new GameObject("ToolFake");
		toolFake.transform.parent = base.transform.parent;
		toolFake.transform.localScale = Vector3.one;
		toolFake.transform.position = toolFake.transform.position;
	}

	public UIRoot GetRoot(Transform t)
	{
		UIRoot component = t.GetComponent<UIRoot>();
		if ((bool)component)
		{
			return component;
		}
		return GetRoot(t.parent);
	}

	private void Update()
	{
		if (string.IsNullOrEmpty(nameElementToPoint))
		{
			return;
		}
		if (elementToPoint == null)
		{
			elementToPoint = GameObject.Find(nameElementToPoint);
			if (elementToPoint == null)
			{
				return;
			}
		}
		toolFake.transform.position = elementToPoint.transform.position;
		Vector3 localPosition = toolFake.transform.localPosition;
		Vector3 localPosition2 = base.transform.localPosition;
		float num = (localPosition2.x - localPosition.x) / (float)r.manualWidth;
		float num2 = (localPosition2.y - localPosition.y) / (float)r.manualHeight;
		Debug.LogError("X: " + num + "    Y: " + num2);
	}
}
