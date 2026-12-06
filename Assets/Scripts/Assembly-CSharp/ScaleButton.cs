using UnityEngine;

public class ScaleButton : MonoBehaviour
{
	public bool scaleAll;

	public bool scaleNextLevel;

	public bool scaleParent;

	public bool OnScale = true;

	public float Scale = 0.8f;

	private float timeScale = 0.05f;

	private bool _canScale = true;

	private Vector3 _scale = Vector3.zero;

	private void Start()
	{
		_scale = base.transform.localScale;
	}

	private void Update()
	{
		if (scaleAll)
		{
			base.transform.localScale += Time.deltaTime * _scale;
			float alpha = GetComponent<UISprite>().alpha;
			alpha -= Time.deltaTime;
			if (base.transform.localScale.x > 2f)
			{
				base.transform.localScale = _scale;
				alpha = 1f;
			}
			GetComponent<UISprite>().alpha = alpha;
		}
		if (scaleNextLevel)
		{
			scaleNextLevel = false;
			scaleButtonNextStep();
		}
	}

	public void scaleButtonNextStep()
	{
		GameObject gameObject = base.gameObject;
		if (scaleParent)
		{
			gameObject = gameObject.transform.parent.gameObject;
		}
		_scale = gameObject.transform.localScale;
		iTween.ScaleTo(gameObject, iTween.Hash("scale", _scale * Scale, "time", 0.5f, "easetype", "linear", "loopType", "pingPong", "ignoretimescale", true));
	}

	public void scaleButton()
	{
		if (OnScale && _canScale)
		{
			_canScale = false;
			GameObject gameObject = base.gameObject;
			if (scaleParent)
			{
				gameObject = gameObject.transform.parent.gameObject;
				_scale = gameObject.transform.localScale;
			}
			iTween.Stop(gameObject);
			iTween.ScaleTo(gameObject, iTween.Hash("scale", _scale * Scale, "time", timeScale, "oncomplete", "onRestoreScale", "oncompletetarget", base.gameObject, "oncompleteparams", gameObject, "easetype", "linear", "ignoretimescale", true));
		}
	}

	public void onRestoreScale(GameObject g)
	{
		iTween.ScaleTo(g, iTween.Hash("scale", _scale, "time", timeScale, "oncomplete", "RestoreScale", "easetype", "linear", "ignoretimescale", true));
	}

	public void onRestoreScale()
	{
		iTween.ScaleTo(base.gameObject, iTween.Hash("scale", _scale, "time", timeScale, "oncomplete", "RestoreScale", "easetype", "linear", "ignoretimescale", true));
	}

	private void RestoreScale()
	{
		_canScale = true;
	}
}
