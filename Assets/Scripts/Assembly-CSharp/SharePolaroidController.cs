using System;
using System.Collections;
using UnityEngine;

public class SharePolaroidController : MonoBehaviour
{
	public UIWidget ScalerWidget;

	public UITexture PolaroidTexture;

	private Action _afterShareAction;

	private Action _afterFailShareAction;

	public void Init(Texture imgTexture, Action afterShareAction, Action afterFailShareAction)
	{
		PolaroidTexture.mainTexture = imgTexture;
		_afterShareAction = afterShareAction;
		_afterFailShareAction = afterFailShareAction;
		ScalerWidget.transform.localScale = new Vector3(5f, 5f, 1f);
	}

	private void Start()
	{
		TweenScale.Begin(ScalerWidget.gameObject, 0.2f, Vector3.one);
		StartCoroutine(WaitAndShowShare());
	}

	private IEnumerator WaitAndShowShare()
	{
		yield return new WaitForSeconds(0.3f);
		ScreenShotController.Instance.GeneralShare(PolaroidTexture.mainTexture as Texture2D);
	}

	private void OnWillGoForeGround()
	{
		TweenPosition tweenPosition = TweenPosition.Begin(ScalerWidget.gameObject, 0.3f, ScalerWidget.gameObject.transform.localPosition + new Vector3(0f, -1000f, 0f));
		EventDelegate del = new EventDelegate(delegate
		{
			UnityEngine.Object.Destroy(PolaroidTexture.mainTexture);
			PolaroidTexture.mainTexture = null;
			UnityEngine.Object.Destroy(base.gameObject);
		});
		tweenPosition.AddOnFinished(del);
		tweenPosition.delay = 0.4f;
	}

	public void ShareCompleted(string aux)
	{
		if (_afterShareAction != null)
		{
			_afterShareAction();
		}
	}

	public void ShareFailed(string aux)
	{
		if (_afterFailShareAction != null)
		{
			_afterFailShareAction();
		}
	}

	public void RemovePolaroid(string aux)
	{
		OnWillGoForeGround();
	}
}
