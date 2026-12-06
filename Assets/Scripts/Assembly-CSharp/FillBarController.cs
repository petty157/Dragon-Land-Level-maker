using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(UIProgressBar))]
public class FillBarController : MonoBehaviour
{
	[HideInInspector]
	public bool FinishFullBar;

	public UISprite backgroundBar;

	public UISprite markBar;

	public UISprite fillBar;

	public bool vertical;

	private bool animating;

	private int timesToIncrease;

	private float initialPercentage;

	private float endPercentage;

	private float remainingPercentage;

	private Action finishedAnimation;

	private Action barReachesMax;

	private UIProgressBar progressBar;

	private UIProgressBar progressBarMark;

	public GameObject particleMover;

	public GameObject particleParent;

	private UIWidget particleWidget;

	private GameObject particleEffect;

	private bool animatingMarkBar;

	private bool animatingProgressBar;

	private bool reachedMax;

	private float timeToIncrease = 1f;

	private float timeToIncreaseMarkBar = 1f;

	private float timePassed;

	private void SetProgressBar(string layer)
	{
		progressBar = base.gameObject.GetComponent<UIProgressBar>();
		progressBar.foregroundWidget = fillBar;
		progressBar.backgroundWidget = backgroundBar;
		progressBarMark = markBar.gameObject.GetComponent<UIProgressBar>();
		progressBarMark.foregroundWidget = markBar;
		progressBarMark.backgroundWidget = backgroundBar;
		if (particleParent.transform.childCount == 0)
		{
			GameObject original = Resources.Load("GUI/PFX_StatusBar_loop") as GameObject;
			original = UnityEngine.Object.Instantiate(original);
			original.transform.parent = particleParent.transform;
			original.transform.localScale = new Vector3(1f, 1f, 360f);
			original.transform.localPosition = Vector3.zero;
			original.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer(layer));
			particleParent.SetActive(false);
		}
		particleWidget = particleMover.GetComponent<UIWidget>();
		particleWidget.width = fillBar.width;
	}

	public void Reset()
	{
		if (particleWidget != null)
		{
			particleWidget.width = (int)(0f * initialPercentage);
		}
		animating = false;
		if (particleParent.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(particleParent.transform.GetChild(0).gameObject);
		}
	}

	public void SetStartSize(float startValue, string layer)
	{
		SetProgressBar(layer);
		progressBar.value = startValue;
		progressBarMark.value = startValue;
	}

	public void SetMarkBarTime(float timeMarkBar)
	{
		timeToIncreaseMarkBar = timeMarkBar;
		timePassed = timeMarkBar * initialPercentage;
	}

	public void SetSize(float startValue, float endValue, int amountToIncrease, Action onFinishAction, Action onBarReachMax)
	{
		SetProgressBar("GUILevel3");
		finishedAnimation = onFinishAction;
		barReachesMax = onBarReachMax;
		timesToIncrease = amountToIncrease;
		initialPercentage = startValue;
		endPercentage = ((timesToIncrease <= 0) ? endValue : 1f);
		remainingPercentage = endValue;
		reachedMax = false;
		timePassed = timeToIncreaseMarkBar * initialPercentage;
		animating = true;
		animatingMarkBar = true;
		animatingProgressBar = false;
	}

	private IEnumerator WaitAndAnimate()
	{
		yield return new WaitForSeconds(0.3f);
		animatingProgressBar = true;
		particleWidget.width = (int)((float)fillBar.width * initialPercentage);
		particleParent.SetActive(true);
	}

	private void ModifyMarkBar()
	{
		timePassed += Time.unscaledDeltaTime;
		float num = Mathf.Lerp(initialPercentage, endPercentage, timePassed / ((!(timeToIncreaseMarkBar > 0f)) ? 1f : timeToIncreaseMarkBar));
		if (timeToIncreaseMarkBar == 0f)
		{
			num = endPercentage;
		}
		if (num >= 1f)
		{
			num = 1f;
			reachedMax = true;
		}
		else if (num <= -1f)
		{
			num = -1f;
			reachedMax = true;
		}
		progressBarMark.value = num;
		particleWidget.width = (int)(num * (float)fillBar.width);
		if (reachedMax && barReachesMax != null)
		{
			timePassed = initialPercentage * timeToIncrease;
			animatingMarkBar = false;
			StartCoroutine(WaitAndAnimate());
			reachedMax = false;
			particleParent.SetActive(false);
		}
		else if (!reachedMax && timesToIncrease == 0 && num == endPercentage)
		{
			timePassed = initialPercentage * timeToIncrease;
			animatingMarkBar = false;
			StartCoroutine(WaitAndAnimate());
			particleParent.SetActive(false);
		}
	}

	private void ModifyBar()
	{
		timePassed += Time.unscaledDeltaTime;
		float num = Mathf.Lerp(initialPercentage, endPercentage, timePassed / timeToIncrease);
		if (num >= 1f)
		{
			num = 1f;
			reachedMax = true;
		}
		else if (num <= -1f)
		{
			num = -1f;
			reachedMax = true;
		}
		progressBar.value = num;
		particleWidget.width = (int)(num * (float)fillBar.width);
		if (reachedMax && barReachesMax != null)
		{
			barReachesMax();
		}
		else if (!reachedMax && timesToIncrease == 0 && num == endPercentage)
		{
			animating = false;
			particleParent.SetActive(false);
			if (FinishFullBar)
			{
				progressBar.value = 1f;
			}
			if (finishedAnimation != null)
			{
				finishedAnimation();
			}
		}
	}

	private void Update()
	{
		if (!animating)
		{
			return;
		}
		if (animatingMarkBar)
		{
			ModifyMarkBar();
		}
		if (!animatingProgressBar)
		{
			return;
		}
		if (reachedMax)
		{
			if (timesToIncrease > 0)
			{
				reachedMax = false;
				timesToIncrease--;
				timePassed = 0f;
				initialPercentage = 0f;
				float num = 0f;
				if (timesToIncrease > 0)
				{
					endPercentage = 1f;
					num = 0f;
				}
				else if (FinishFullBar)
				{
					endPercentage = remainingPercentage;
					num = 1f;
				}
				else
				{
					endPercentage = remainingPercentage;
					num = endPercentage;
				}
				progressBarMark.value = num;
			}
		}
		else
		{
			ModifyBar();
		}
	}
}
