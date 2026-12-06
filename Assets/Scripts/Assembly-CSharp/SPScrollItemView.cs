using UnityEngine;

public class SPScrollItemView : MonoBehaviour
{
	[HideInInspector]
	public delegate bool VisibilityDelegate();

	public UISprite backgroundSprite;

	public UIPanel panel;

	public SPScrollView listPopulator;

	private BoxCollider thisCollider;

	public int itemNumber;

	public int itemDataIndex;

	private bool isVisible = true;

	[HideInInspector]
	public VisibilityDelegate verifyVisibilityDel;

	public int sizeCell;

	private void Start()
	{
		thisCollider = GetComponent<BoxCollider>();
	}

	private void Update()
	{
		CheckVisibilty();
	}

	public bool verifyVisibility()
	{
		if (verifyVisibilityDel != null)
		{
			return verifyVisibilityDel();
		}
		return true;
	}

	public void CheckVisibilty(bool non = false)
	{
		bool flag = true;
		if (panel == null || non)
		{
			return;
		}
		flag = panel.GetPercentageVisibility(backgroundSprite) > 0.5f;
		if (flag != isVisible && thisCollider != null)
		{
			isVisible = flag;
			thisCollider.enabled = isVisible;
			if (base.gameObject.activeInHierarchy && !isVisible)
			{
				StartCoroutine(listPopulator.ItemIsInvisible(itemNumber));
			}
		}
	}
}
