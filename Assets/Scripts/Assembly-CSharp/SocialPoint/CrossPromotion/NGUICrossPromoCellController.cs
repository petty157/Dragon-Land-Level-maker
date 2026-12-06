using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	public class NGUICrossPromoCellController : ICrossPromoCellController
	{
		public UITexture BannerObject;

		public UITexture IconObject;

		public UITexture ButtonTexture;

		private UIPanel _panel;

		public override void InitCell(CrossPromotionManager crossPromoManager, IPopupCrossPromoController popupController, int bannerId, int position)
		{
			base.InitCell(crossPromoManager, popupController, bannerId, position);
			base.gameObject.GetComponent<UIWidget>().width = Mathf.CeilToInt(popupController.CellWidth);
			base.gameObject.GetComponent<UIWidget>().height = Mathf.CeilToInt(popupController.CellHeight);
			CrossPromotionBannerData crossPromotionBannerData = _cpm.Data.bannerInfo[bannerId];
			BannerObject.mainTexture = _cpm.GetTexture2DForPopupImage(crossPromotionBannerData.bgImage);
			IconObject.mainTexture = _cpm.GetTexture2DForPopupImage(crossPromotionBannerData.iconImage);
			ButtonTexture.mainTexture = _cpm.GetTexture2DForPopupImage(crossPromotionBannerData.buttonTextImage);
			_panel = GetComponent<UIDragScrollView>().scrollView.panel;
		}

		protected override void CheckVisibilty()
		{
			float num = 0f;
			if (_panel == null)
			{
				_panel = GetComponent<UIDragScrollView>().scrollView.panel;
				return;
			}
			num = _panel.GetPercentageVisibility(BannerObject);
			if (num >= 0.5f)
			{
				SendVisibilityEvent();
			}
		}

		public override void SetBannerGrey()
		{
			BannerObject.color = Color.grey;
		}

		public override void SetBannerWhite()
		{
			BannerObject.color = Color.white;
		}
	}
}
