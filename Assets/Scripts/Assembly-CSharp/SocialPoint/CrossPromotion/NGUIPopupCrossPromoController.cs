using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	public class NGUIPopupCrossPromoController : IPopupCrossPromoController
	{
		public GameObject GridObj;

		public UIWidget PopupSprite;

		public UITexture TitleTexture;

		public override void Init(CrossPromotionManager crossPromoManager, Action closeCallback)
		{
			base.Init(crossPromoManager, closeCallback);
			TitleTexture.mainTexture = _cpm.GetTexture2DForPopupImage(_cpm.Data.popupTitleImage);
			StartCoroutine(WaitAndReset());
		}

		public IEnumerator WaitAndReset()
		{
			yield return 0;
			GridObj.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		}

		public override void SetPopupSize()
		{
			UIWidget component = GridObj.transform.parent.parent.GetComponent<UIWidget>();
			component.width = Mathf.CeilToInt(base.CellWidth);
			component.height = Mathf.CeilToInt(base.CellHeight * _cpm.Data.popupHeightFactor);
			PopupSprite.ResetAndUpdateAnchors();
		}

		public override Vector2 GetPopupSize()
		{
			return new Vector2(PopupSprite.width, PopupSprite.height);
		}

		public override Vector2 GetScreenSize()
		{
			UIWidget component = PopupSprite.transform.parent.GetComponent<UIWidget>();
			return new Vector2(component.width, component.height);
		}

		protected override void CreateCells()
		{
			CellPrefab.SetActive(false);
			GridObj.GetComponent<UIGrid>().cellHeight = base.CellHeight;
			GridObj.GetComponent<UIGrid>().cellWidth = base.CellWidth;
			int num = 0;
			foreach (KeyValuePair<int, CrossPromotionBannerData> item in _cpm.Data.bannerInfo)
			{
				GameObject gameObject = NGUITools.AddChild(GridObj, CellPrefab);
				gameObject.SetActive(true);
				NGUICrossPromoCellController component = gameObject.GetComponent<NGUICrossPromoCellController>();
				component.InitCell(_cpm, this, item.Value.uid, num);
				GameObject anchor = null;
				gameObject.GetComponent<UIWidget>().SetAnchor(anchor);
				GridObj.GetComponent<UIGrid>().Reposition();
				GridObj.transform.parent.GetComponent<UIScrollView>().ResetPosition();
				num++;
			}
		}
	}
}
