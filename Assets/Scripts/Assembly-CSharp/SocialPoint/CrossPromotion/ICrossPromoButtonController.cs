using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	public class ICrossPromoButtonController : MonoBehaviour
	{
		protected CrossPromotionManager _cpm;

		public static ICrossPromoButtonController Create(CrossPromotionManager crossManager, Transform parent, bool rescale = false)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("CrossPromoButton") as GameObject);
			gameObject.transform.parent = parent;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.GetComponent<ICrossPromoButtonController>().Init(crossManager, rescale);
			return gameObject.GetComponent<ICrossPromoButtonController>();
		}

		public virtual void Init(CrossPromotionManager crossManager, bool rescale)
		{
			_cpm = crossManager;
			_cpm.SendIconImpressedEvent();
		}

		public void OnPressButton()
		{
			_cpm.SendIconClickedEvent();
			_cpm.TryOpenPopup();
		}
	}
}
