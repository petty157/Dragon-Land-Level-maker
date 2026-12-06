using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	public class ICrossPromoCellController : MonoBehaviour
	{
		public GameObject NewGame;

		protected int _bannerId;

		protected int _position;

		private bool _selfGame;

		private bool _isNew;

		protected CrossPromotionManager _cpm;

		protected IPopupCrossPromoController _pc;

		protected bool _sentTrack;

		public virtual void InitCell(CrossPromotionManager crossPromoManager, IPopupCrossPromoController popupController, int bannerId, int position)
		{
			_cpm = crossPromoManager;
			_pc = popupController;
			_bannerId = bannerId;
			_position = position;
			CrossPromotionBannerData crossPromotionBannerData = _cpm.Data.bannerInfo[bannerId];
			_selfGame = crossPromotionBannerData.currentGame;
			_isNew = crossPromotionBannerData.showRibbon;
			NewGame.SetActive(_isNew);
		}

		public void OnClickBanner()
		{
			OnButtonPressed();
		}

		public void OnButtonPressed()
		{
			bool flag = !_selfGame;
			_pc.SetActivityView(flag);
			_cpm.SendBannerClickedEvent(_bannerId, _position, flag, _selfGame, delegate
			{
				_pc.OnClose();
			});
		}

		private void Update()
		{
			CheckVisibilty();
		}

		protected virtual void CheckVisibilty()
		{
		}

		protected void SendVisibilityEvent()
		{
			if (!_sentTrack)
			{
				_cpm.SendBannerImpressedEvent(_bannerId, _position);
				_sentTrack = true;
			}
		}

		public virtual void SetBannerGrey()
		{
		}

		public virtual void SetBannerWhite()
		{
		}
	}
}
