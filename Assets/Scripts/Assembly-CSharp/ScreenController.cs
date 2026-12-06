using UnityEngine;

public class ScreenController : ViewController
{
	private static ScreenController Create()
	{
		GameObject gameObject = new GameObject();
		ScreenController screenController = gameObject.AddComponent<ScreenController>();
		screenController.Init();
		return screenController;
	}

		public override void Init()
	{
		GameObject p = null;
		if (UIController.Instance != null)
		{
			p = UIController.Instance.SceneParentSafe;
		}
		if (p != null)
		{
			base.transform.parent = p.transform;
		}
		base.transform.localPosition = Vector3.zero;
		base.transform.localScale = Vector3.one;
		base.transform.localRotation = Quaternion.identity;
	}

	public override void OnClose()
	{
	}

	public virtual void PreActiveObjectReload()
	{
	}

	public override void ReloadData()
	{
	}

	public override void Show(bool show)
	{
		base.gameObject.SetActive(show);
	}

	public override void Close()
	{
	}

	public virtual void OnBack()
	{
	}
}
