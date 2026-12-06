using System;
using UnityEngine;

public class ViewController : MonoBehaviour
{
	public Action ThrowTutorialOnClose;

	private static ViewController Create()
	{
		GameObject gameObject = new GameObject();
		ViewController viewController = gameObject.AddComponent<ViewController>();
		viewController.Init();
		return viewController;
	}

		public virtual void Init()
	{
		GameObject p = null;
		if (UIController.Instance != null)
		{
			p = UIController.Instance.PopupParentSafe;
		}
		if (p != null)
		{
			base.transform.parent = p.transform;
		}
		base.transform.localPosition = Vector3.zero;
		base.transform.localScale = Vector3.one;
		base.transform.localRotation = Quaternion.identity;
	}

	public virtual void ReloadData()
	{
	}

	public virtual bool CanBeClosed()
	{
		return true;
	}

	public virtual void Show(bool show)
	{
		base.gameObject.SetActive(show);
	}

	public virtual void OnClose()
	{
		if (ThrowTutorialOnClose != null)
		{
			ThrowTutorialOnClose();
		}
		UIController.Instance.Pop();
	}

	public virtual void Close()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void updateColliders(bool enable, Transform t = null)
	{
		if (t == null)
		{
			t = base.transform;
		}
		BoxCollider component = t.gameObject.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = enable;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			updateColliders(enable, t.GetChild(i));
		}
	}

	public Camera GetCameraGivenLayer(int nameLayer)
	{
		Camera[] array = UnityEngine.Object.FindObjectsOfType<Camera>();
		int num = 1 << nameLayer;
		Camera[] array2 = array;
		foreach (Camera camera in array2)
		{
			if (camera.cullingMask == num)
			{
				return camera;
			}
		}
		return null;
	}

	public void SetViewPortRect(Rect viewport, int nameLayer)
	{
		Camera cameraGivenLayer = GetCameraGivenLayer(nameLayer);
		if (cameraGivenLayer == null)
		{
			Debug.LogError("No Camera with cullingMask:  " + LayerMask.LayerToName(nameLayer));
		}
		else
		{
			cameraGivenLayer.rect = viewport;
		}
	}

	public void SetActiveButtons(bool enable, Transform t = null)
	{
		if (t == null)
		{
			t = base.transform;
		}
		if ((bool)t.gameObject.GetComponent<UIButton>())
		{
			t.gameObject.GetComponent<UIButton>().isEnabled = enable;
		}
		foreach (Transform item in t)
		{
			SetActiveButtons(enable, item);
		}
	}
}
