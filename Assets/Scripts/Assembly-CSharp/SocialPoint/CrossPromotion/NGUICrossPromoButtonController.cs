using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	public class NGUICrossPromoButtonController : ICrossPromoButtonController
	{
		public UITexture ButtonTexture;

		public override void Init(CrossPromotionManager crossManager, bool rescale)
		{
			base.Init(crossManager, rescale);
			rescale = rescale && base.transform.parent != null;
			if (rescale)
			{
				UIWidget component = base.transform.parent.GetComponent<UIWidget>();
				if (component != null)
				{
					UIWidget component2 = GetComponent<UIWidget>();
					component2.height = component.height;
				}
				else
				{
					Debug.LogError("Parent " + base.transform.parent.name + " must have a component UIWidget to rescale");
				}
			}
			ButtonTexture.mainTexture = _cpm.GetIconImage();
		}
	}
}
